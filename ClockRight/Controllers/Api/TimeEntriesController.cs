using ClockRight.Data;
using ClockRight.DTOs;
using ClockRight.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class TimeEntriesController(ApplicationDbContext db) : ControllerBase
{
    private const int EarlyClockInGraceMinutes = 15;
    private const int LateClockInGraceMinutes = 10;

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

        var now = DateTime.UtcNow;
        Shift? shift = null;

        if (request.ShiftId.HasValue)
        {
            shift = await db.Shifts
                .Include(s => s.Position)
                .Include(s => s.Assignments)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == request.ShiftId.Value, cancellationToken);

            if (shift is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Shift not found",
                    Detail = $"No shift found with ID {request.ShiftId.Value}.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if (shift.Assignments.Count > 0 &&
                !shift.Assignments.Any(a => a.EmployeeId == employee.Id))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Employee not assigned to shift",
                    Detail = $"Employee {employee.FullName} is not scheduled on shift {shift.Id}.",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var earliestAllowed = shift.StartTime.AddMinutes(-EarlyClockInGraceMinutes);
            if (now < earliestAllowed)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Clock-in too early",
                    Detail = $"Clock-in is allowed no more than {EarlyClockInGraceMinutes} minutes before shift start ({earliestAllowed:u}).",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            if (now > shift.EndTime)
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Shift already ended",
                    Detail = $"Cannot clock in after shift end time ({shift.EndTime:u}).",
                    Status = StatusCodes.Status400BadRequest
                });
            }

            var activeShiftClockIns = await db.TimeEntries
                .CountAsync(
                    t => t.ShiftId == shift.Id && t.ClockOut == null,
                    cancellationToken);

            if (activeShiftClockIns >= shift.RequiredStaff)
            {
                var roleName = shift.Position?.Name ?? $"Position #{shift.PositionId}";
                return Conflict(new ProblemDetails
                {
                    Title = "Role capacity reached for shift",
                    Detail = $"Shift {shift.Id} ({roleName}) already has {activeShiftClockIns} of {shift.RequiredStaff} required staff clocked in.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            var lateThreshold = shift.StartTime.AddMinutes(LateClockInGraceMinutes);
            var isLate = now > lateThreshold;
            _ = isLate;
        }

        var entry = new TimeEntry
        {
            EmployeeId = employee.Id,
            ShiftId = request.ShiftId,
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
        openEntry.ClockOut = now < openEntry.ClockIn ? openEntry.ClockIn : now;

        await db.SaveChangesAsync(cancellationToken);

        openEntry.Employee = employee;
        return Ok(MapToResponse(openEntry));
    }

    private static TimeEntryResponse MapToResponse(TimeEntry entry)
    {
        double? hoursWorked = null;
        if (entry.ClockOut.HasValue)
        {
            var elapsedHours = (entry.ClockOut.Value - entry.ClockIn).TotalHours;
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