using System.Security.Claims;
using ClockRight.Data;
using ClockRight.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Controllers;

[Authorize]
public sealed class TimeClockController(ApplicationDbContext db) : Controller
{
    private const int EarlyClockInGraceMinutes = 15;
    private const int MaxEmployeesPerShift = 1;

    [HttpGet]
    public async Task<IActionResult> Index(int? employeeId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var linkedEmployee = await db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

        var employees = await db.Employees
            .AsNoTracking()
            .Where(e => e.IsActive)
            .OrderBy(e => e.FirstName)
            .ThenBy(e => e.LastName)
            .ToListAsync(cancellationToken);

        int selectedEmployeeId;
        if (User.IsInRole("Manager") && employeeId.HasValue)
        {
            selectedEmployeeId = employeeId.Value;
        }
        else if (linkedEmployee is not null)
        {
            selectedEmployeeId = linkedEmployee.Id;
        }
        else
        {
            selectedEmployeeId = 0;
        }
        
        var allEntries = User.IsInRole("Manager") 
            ? await db.TimeEntries
                .AsNoTracking()
                .Include(t => t.Employee)
                .Include(t => t.Shift)
                .ThenInclude(s => s!.Position)
                .OrderByDescending(t => t.ClockIn)
                .ToListAsync(cancellationToken)
            : new List<TimeEntry>();
        
        
        var selectedEmployee = employees.FirstOrDefault(e => e.Id == selectedEmployeeId);

        var openEntry = await db.TimeEntries
            .AsNoTracking()
            .Include(t => t.Shift)
                .ThenInclude(s => s!.Position)
            .FirstOrDefaultAsync(
                t => t.EmployeeId == selectedEmployeeId && t.ClockOut == null,
                cancellationToken);

        var rawAssignedShifts = await db.ShiftAssignments
            .AsNoTracking()
            .Where(sa => sa.EmployeeId == selectedEmployeeId)
            .Include(sa => sa.Shift)
            .ThenInclude(s => s!.Position)
            .Select(sa => sa.Shift!)
            .ToListAsync(cancellationToken);

        var assignedShifts = rawAssignedShifts
            .Where(s => s is not null)
            .OrderByDescending(s => NormalizeToUtc(s!.StartTime))
            .ThenByDescending(s => NormalizeToUtc(s!.EndTime))
            .ToList();

        var recentEntries = await db.TimeEntries
            .AsNoTracking()
            .Include(t => t.Shift)
                .ThenInclude(s => s!.Position)
            .Where(t => t.EmployeeId == selectedEmployeeId)
            .OrderByDescending(t => t.ClockIn)
            .Take(10)
            .ToListAsync(cancellationToken);
        
        

        ViewBag.Employee = selectedEmployee;
        ViewBag.Employees = employees;
        ViewBag.SelectedEmployeeId = selectedEmployeeId;
        ViewBag.OpenEntry = openEntry;
        ViewBag.AssignedShifts = assignedShifts;
        ViewBag.RecentEntries = recentEntries;
        ViewBag.AllEntries = allEntries;

        return View();
    }
    
    [HttpGet]
    [Authorize(Roles = "Manager,PayrollAdmin")]
    public async Task<IActionResult> AllTimeEntries(CancellationToken cancellationToken)
    {
        var allEntries = await db.TimeEntries
            .AsNoTracking()
            .Include(t => t.Employee)
            .Include(t => t.Shift)
            .ThenInclude(s => s!.Position)
            .OrderByDescending(t => t.ClockIn)
            .ToListAsync(cancellationToken);

        return View(allEntries);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClockIn(int employeeId, CancellationToken cancellationToken)
    {
        var allowedEmployeeId = await ResolveEmployeeIdAsync(employeeId, cancellationToken);
        if (allowedEmployeeId is null)
        {
            TempData["Error"] = "Your login is not linked to an employee record.";
            return RedirectToAction(nameof(Index));
        }
        employeeId = allowedEmployeeId.Value;
        
        var employee = await db.Employees
            .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

        if (employee is null || !employee.IsActive)
        {
            TempData["Error"] = "Employee was not found or is inactive.";
            return RedirectToAction(nameof(Index), new { employeeId });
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
            TempData["Error"] = $"{employee.FullName} has approved time off today and cannot clock in.";
            return RedirectToAction(nameof(Index), new { employeeId });
        }

        var hasOpenEntry = await db.TimeEntries
            .AnyAsync(t => t.EmployeeId == employee.Id && t.ClockOut == null, cancellationToken);

        if (hasOpenEntry)
        {
            TempData["Error"] = $"{employee.FullName} is already clocked in.";
            return RedirectToAction(nameof(Index), new { employeeId });
        }

        var earliestStart = now.AddMinutes(EarlyClockInGraceMinutes);

        var assignedShifts = await db.ShiftAssignments
            .AsNoTracking()
            .Where(sa => sa.EmployeeId == employee.Id)
            .Include(sa => sa.Shift)
                .ThenInclude(s => s!.Position)
            .Select(sa => sa.Shift!)
            .ToListAsync(cancellationToken);

        var eligibleShifts = assignedShifts
            .Where(s =>
            {
                var startUtc = NormalizeToUtc(s.StartTime);
                var endUtc = NormalizeToUtc(s.EndTime);
                return endUtc > now && startUtc <= earliestStart;
            })
            .ToList();

        if (eligibleShifts.Count == 0)
        {
            TempData["Error"] = $"No active or upcoming shift open for {employee.FullName} right now (past shifts cannot be clocked into).";
            return RedirectToAction(nameof(Index), new { employeeId });
        }

        if (eligibleShifts.Count > 1)
        {
            TempData["Error"] = $"{employee.FullName} has multiple overlapping shifts right now.";
            return RedirectToAction(nameof(Index), new { employeeId });
        }

        var shift = eligibleShifts[0];
        var maxAllowed = Math.Min(MaxEmployeesPerShift, Math.Max(1, shift.RequiredStaff));

        var distinctAssignedCount = await db.ShiftAssignments
            .AsNoTracking()
            .Where(sa => sa.ShiftId == shift.Id)
            .Select(sa => sa.EmployeeId)
            .Distinct()
            .CountAsync(cancellationToken);

        if (distinctAssignedCount > maxAllowed)
        {
            TempData["Error"] = $"Shift #{shift.Id} already exceeds the 1-employee limit.";
            return RedirectToAction(nameof(Index), new { employeeId });
        }

        db.TimeEntries.Add(new TimeEntry
        {
            EmployeeId = employee.Id,
            ShiftId = shift.Id,
            ClockIn = now,
            ClockOut = null
        });

        await db.SaveChangesAsync(cancellationToken);
        TempData["Success"] = $"{employee.FullName} clocked in to {shift.Position?.Name ?? "Shift"} (#{shift.Id}) at {now:HH:mm} UTC.";
        return RedirectToAction(nameof(Index), new { employeeId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ClockOut(int employeeId, CancellationToken cancellationToken)
    {
        var allowedEmployeeId = await ResolveEmployeeIdAsync(employeeId, cancellationToken);
        if (allowedEmployeeId is null)
        {
            TempData["Error"] = "Your login is not linked to an employee record.";
            return RedirectToAction(nameof(Index));
        }
        employeeId = allowedEmployeeId.Value;
        
        var employee = await db.Employees
            .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

        if (employee is null)
        {
            TempData["Error"] = "Employee not found.";
            return RedirectToAction(nameof(Index), new { employeeId });
        }

        var openEntry = await db.TimeEntries
            .Where(t => t.EmployeeId == employeeId && t.ClockOut == null)
            .OrderByDescending(t => t.ClockIn)
            .FirstOrDefaultAsync(cancellationToken);

        if (openEntry is null)
        {
            TempData["Error"] = $"{employee.FullName} has no active clock-in.";
            return RedirectToAction(nameof(Index), new { employeeId });
        }

        var now = DateTime.UtcNow;
        var clockInUtc = NormalizeToUtc(openEntry.ClockIn);
        openEntry.ClockOut = now < clockInUtc ? clockInUtc : now;

        await db.SaveChangesAsync(cancellationToken);

        var hours = Math.Round((openEntry.ClockOut.Value - clockInUtc).TotalHours, 2);
        TempData["Success"] = $"{employee.FullName} clocked out at {openEntry.ClockOut.Value:HH:mm} UTC ({hours:0.00} hrs).";
        return RedirectToAction(nameof(Index), new { employeeId });
    }

    
    // Employees can only clock themselves in/out; managers can act for any employee.
    private async Task<int?> ResolveEmployeeIdAsync(int requestedEmployeeId, CancellationToken cancellationToken)
    {
        if (User.IsInRole("Manager"))
            return requestedEmployeeId;

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var linkedEmployee = await db.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

        return linkedEmployee?.Id;
    }
    
    private static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(value, DateTimeKind.Unspecified))
        };
    
    
}