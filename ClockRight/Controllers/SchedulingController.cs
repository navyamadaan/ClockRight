using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClockRight.Data;
using ClockRight.Models;
using ClockRight.Services;

namespace ClockRight.Controllers
{
    [Authorize]
    public class SchedulingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly SchedulingService _schedulingService;

        public SchedulingController(
            ApplicationDbContext context,
            SchedulingService schedulingService)
        {
            _context = context;
            _schedulingService = schedulingService;
        }

        // Display weekly schedules (Manager)
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Index()
        {
            var shifts = await _context.Shifts
                .Include(s => s.Position)
                .Include(s => s.Assignments)
                    .ThenInclude(a => a.Employee)
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            return View(shifts);
        }

        // GET: Display employee assignment form (Manager)
        [HttpGet]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Assign(int shiftId)
        {
            var shift = await _context.Shifts
                .Include(s => s.Position)
                .FirstOrDefaultAsync(s => s.Id == shiftId);

            if (shift == null)
                return NotFound();

            var employees = await _context.Employees
                .Where(e => e.IsActive)
                .OrderBy(e => e.FirstName)
                .ToListAsync();

            ViewBag.Employees = new SelectList(
                employees, "Id", "FullName");

            return View(shift);
        }

        // POST: Assign employee with all scheduling rules (Manager)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Assign(
            int shiftId, int employeeId)
        {
            var shift = await _context.Shifts
                .FirstOrDefaultAsync(s => s.Id == shiftId);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e =>
                    e.Id == employeeId && e.IsActive);

            if (shift == null || employee == null)
                return BadRequest();

            // Prevent duplicate assignments
            bool alreadyAssigned = await _context
                .ShiftAssignments
                .AnyAsync(a =>
                    a.ShiftId == shiftId &&
                    a.EmployeeId == employeeId);

            if (alreadyAssigned)
            {
                TempData["Error"] =
                    "Employee is already assigned to this shift.";

                return RedirectToAction(
                    nameof(Assign), new { shiftId });
            }

            // Capacity: shift already has the staff it needs
            int assignedCount = await _context.ShiftAssignments
                .CountAsync(a => a.ShiftId == shiftId);

            if (assignedCount >= shift.RequiredStaff)
            {
                TempData["Error"] =
                    $"This shift is already fully staffed " +
                    $"({assignedCount}/{shift.RequiredStaff}).";

                return RedirectToAction(
                    nameof(Assign), new { shiftId });
            }

            // Qualification: employee must be qualified for the shift's position
            bool isQualified = await _context.Qualifications
                .AnyAsync(q =>
                    q.EmployeeId == employeeId &&
                    q.PositionId == shift.PositionId);

            if (!isQualified)
            {
                TempData["Error"] =
                    "This employee is not qualified for this position.";

                return RedirectToAction(
                    nameof(Assign), new { shiftId });
            }

            // Check overlapping shifts
            bool hasConflict = await _schedulingService
                .HasOverlappingShiftAsync(employeeId, shift);

            if (hasConflict)
            {
                TempData["Error"] =
                    "Scheduling conflict! This employee " +
                    "already has an overlapping shift.";

                return RedirectToAction(
                    nameof(Assign), new { shiftId });
            }

            // Check rest period between shifts
            bool insufficientRest = await _schedulingService
                .HasInsufficientRestAsync(employeeId, shift);

            if (insufficientRest)
            {
                TempData["Error"] =
                    "Rest Period Warning! This employee has less " +
                    "than 8 hours between scheduled shifts. " +
                    "Please review the schedule.";

                return RedirectToAction(
                    nameof(Assign), new { shiftId });
            }

            // Prevent scheduling during approved time off
            var shiftStartDate =
                DateOnly.FromDateTime(shift.StartTime);

            var shiftEndDate =
                DateOnly.FromDateTime(
                    shift.EndTime.AddTicks(-1));

            bool hasApprovedTimeOff = await _context
                .Set<TimeOffRequest>()
                .AnyAsync(r =>
                    r.EmployeeId == employeeId &&
                    r.Status == RequestStatus.Approved &&
                    r.StartDate <= shiftEndDate &&
                    r.EndDate >= shiftStartDate);

            if (hasApprovedTimeOff)
            {
                TempData["Error"] =
                    "This employee has approved time off " +
                    "during the selected shift. Assignment rejected.";

                return RedirectToAction(
                    nameof(Assign), new { shiftId });
            }

            // Save the assignment
            var assignment = new ShiftAssignment
            {
                ShiftId = shiftId,
                EmployeeId = employeeId,
                AssignedAt = DateTime.UtcNow
            };

            _context.ShiftAssignments.Add(assignment);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Employee assigned successfully!";

            return RedirectToAction(nameof(Index));
        }

        // GET: The logged-in employee's own shifts (Employee)
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> MySchedule()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e => e.UserId == userId);

            if (employee == null)
            {
                ViewBag.Message =
                    "Your login is not linked to an employee record yet. Please contact your manager.";
                return View(new List<Shift>());
            }

            var shifts = await _context.Shifts
                .Include(s => s.Position)
                .Where(s => s.Assignments.Any(a => a.EmployeeId == employee.Id))
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            ViewBag.EmployeeName = employee.FullName;

            return View(shifts);
        }
    }
}