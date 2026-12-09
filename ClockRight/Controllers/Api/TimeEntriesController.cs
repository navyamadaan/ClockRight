using ClockRight.Data;
using ClockRight.DTOs;
using ClockRight.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Controllers.Api;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class TimeEntriesController(ApplicationDbContext db) : ControllerBase
{
    private const int EarlyClockInGraceMinutes = 15;
    private const int MaxEmployeesPerShift = 1;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TimeEntryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TimeEntryResponse>>> GetTimeEntries(
        [FromQuery] int? employeeId,
        CancellationToken cancellationToken)
    {
        var query = db.TimeEntries
            .AsNoTracking()
            .Include(t => t.Employee)
            .Include(t => t.Shift)
                .ThenInclude(s => s!.Position)
            .AsQueryable();

        if (employeeId.HasValue)
        {
            query = query.Where(t => t.EmployeeId == employeeId.Value);
        }

        var entries = await query
            .OrderByDescending(t => t.ClockIn)
            .ToListAsync(cancellationToken);

        return Ok(entries.Select(MapToResponse));
    }

    [HttpPost("clock-in")]
    [ProducesResponseType(typeof(TimeEntryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TimeEntryResponse>> ClockIn(
        [FromBody] ClockInRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await db.Employees
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

        if (employee is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Employee not found",
                Detail = $"No employee found with ID {request.EmployeeId}.",
                Status = StatusCodes.Status404NotFound
            });
        }

        if (!employee.IsActive)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Inactive employee",
                Detail = $"Employee {employee.FullName} is inactive and cannot clock in.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);

        var hasApprovedTimeOff = await db.TimeOffRequests
            .AsNoTracking()
            .AnyAsync(
                r => r.EmployeeId == employee.Id
                    && r.Status == RequestStatus.Approved
                    && r.StartDate <= today
                    && r.EndDate >= today,
                cancellationToken);

        if (hasApprovedTimeOff)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Approved time off",
                Detail = $"Employee {employee.FullName} has approved time off for {today:yyyy-MM-dd} and cannot clock in.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var hasOpenEntry = await db.TimeEntries
            .AnyAsync(t => t.EmployeeId == request.EmployeeId && t.ClockOut == null, cancellationToken);

        if (hasOpenEntry)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Already clocked in",
                Detail = $"Employee {employee.FullName} already has an open time entry. Clock out before clocking in again.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var earliestStart = now.AddMinutes(EarlyClockInGraceMinutes);

        // Look up shifts assigned to this employee that have not already ended
        // and are within the allowed early clock-in window
        var assignedShifts = await db.ShiftAssignments
            .AsNoTracking()
            .Where(sa => sa.EmployeeId == employee.Id)
            .Include(sa => sa.Shift)
                .ThenInclude(s => s!.Position)
            .Select(sa => sa.Shift!)
            .ToListAsync(cancellationToken);

        // Filter out past shifts (where EndTime <= now)
        var activeOrUpcomingShifts = assignedShifts
            .Where(s =>
            {
                var startUtc = NormalizeToUtc(s.StartTime);
                var endUtc = NormalizeToUtc(s.EndTime);
                return endUtc > now && startUtc <= earliestStart;
            })
            .ToList();

        if (activeOrUpcomingShifts.Count == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "No eligible shift found",
                Detail = $"Employee {employee.FullName} has no current or upcoming shift eligible for clock-in (past shifts cannot be clocked into).",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (activeOrUpcomingShifts.Count > 1)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Multiple overlapping shifts",
                Detail = $"Employee {employee.FullName} has more than one shift eligible at this time.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var shift = activeOrUpcomingShifts[0];
        var shiftStartUtc = NormalizeToUtc(shift.StartTime);
        var shiftEndUtc = NormalizeToUtc(shift.EndTime);

        if (shiftEndUtc <= shiftStartUtc)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid shift schedule",
                Detail = $"Shift {shift.Id} has an end time at or before its start time.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        if (shiftEndUtc <= now)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Shift already ended",
                Detail = $"Cannot clock in to past shift {shift.Id} (ended at {shiftEndUtc:u}).",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // Enforce no more than one employee per shift (and respect RequiredStaff)
        var maxAllowedForShift = Math.Min(MaxEmployeesPerShift, Math.Max(1, shift.RequiredStaff));

        var distinctAssignedCount = await db.ShiftAssignments
            .AsNoTracking()
            .Where(sa => sa.ShiftId == shift.Id)
            .Select(sa => sa.EmployeeId)
            .Distinct()
            .CountAsync(cancellationToken);

        var distinctClockedInCount = await db.TimeEntries
            .AsNoTracking()
            .Where(t => t.ShiftId == shift.Id && t.ClockOut == null)
            .Select(t => t.EmployeeId)
            .Distinct()
            .CountAsync(cancellationToken);

        var alreadyAssignedThisEmployee = await db.ShiftAssignments
            .AsNoTracking()
            .AnyAsync(sa => sa.ShiftId == shift.Id && sa.EmployeeId == employee.Id, cancellationToken);

        var alreadyClockedInThisEmployee = await db.TimeEntries
            .AsNoTracking()
            .AnyAsync(t => t.ShiftId == shift.Id && t.EmployeeId == employee.Id && t.ClockOut == null, cancellationToken);

        var projectedStaffCount = Math.Max(distinctAssignedCount, distinctClockedInCount)
            + ((!alreadyAssignedThisEmployee && !alreadyClockedInThisEmployee) ? 1 : 0);

        if (projectedStaffCount > maxAllowedForShift)
        {
            var roleName = shift.Position?.Name ?? $"Position #{shift.PositionId}";
            return Conflict(new ProblemDetails
            {
                Title = "Shift staff limit reached",
                Detail = $"Shift {shift.Id} ({roleName}) cannot have more than {maxAllowedForShift} employee(s).",
                Status = StatusCodes.Status409Conflict
            });
        }

        var entry = new TimeEntry
        {
            EmployeeId = employee.Id,
            ShiftId = shift.Id,
            ClockIn = now,
            ClockOut = null
        };

        db.TimeEntries.Add(entry);
        await db.SaveChangesAsync(cancellationToken);

        entry.Employee = employee;
        entry.Shift = shift;
        return CreatedAtAction(nameof(GetTimeEntries), new { employeeId = employee.Id }, MapToResponse(entry));
    }

    [HttpPost("clock-out")]
    [ProducesResponseType(typeof(TimeEntryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TimeEntryResponse>> ClockOut(
        [FromBody] ClockOutRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await db.Employees
            .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

        if (employee is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Employee not found",
                Detail = $"No employee found with ID {request.EmployeeId}.",
                Status = StatusCodes.Status404NotFound
            });
        }

        var openEntry = await db.TimeEntries
            .Include(t => t.Shift)
                .ThenInclude(s => s!.Position)
            .Where(t => t.EmployeeId == request.EmployeeId && t.ClockOut == null)
            .OrderByDescending(t => t.ClockIn)
            .FirstOrDefaultAsync(cancellationToken);

        if (openEntry is null)
        {
            return Conflict(new ProblemDetails
            {
                Title = "No active clock-in",
                Detail = $"Employee {employee.FullName} has no open clock-in entry to clock out from.",
                Status = StatusCodes.Status409Conflict
            });
        }

        var now = DateTime.UtcNow;
        var clockInUtc = NormalizeToUtc(openEntry.ClockIn);
        openEntry.ClockOut = now < clockInUtc ? clockInUtc : now;

        await db.SaveChangesAsync(cancellationToken);

        openEntry.Employee = employee;
        return Ok(MapToResponse(openEntry));
    }

    private static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(value, DateTimeKind.Unspecified))
        };

    private static TimeEntryResponse MapToResponse(TimeEntry entry)
    {
        double? hoursWorked = null;
        if (entry.ClockOut.HasValue)
        {
            var startUtc = NormalizeToUtc(entry.ClockIn);
            var endUtc = NormalizeToUtc(entry.ClockOut.Value);
            var elapsedHours = (endUtc - startUtc).TotalHours;
            hoursWorked = Math.Round(Math.Max(0, elapsedHours), 2);
        }

        var employeeName = entry.Employee is not null
            ? entry.Employee.FullName
            : $"Employee #{entry.EmployeeId}";

        var positionName = entry.Shift?.Position?.Name ?? "Unassigned";

        return new TimeEntryResponse(
            Id: entry.Id,
            EmployeeId: entry.EmployeeId,
            EmployeeName: employeeName,
            PositionName: positionName,
            ShiftId: entry.ShiftId,
            ClockIn: entry.ClockIn,
            ClockOut: entry.ClockOut,
            HoursWorked: hoursWorked);
    }
}