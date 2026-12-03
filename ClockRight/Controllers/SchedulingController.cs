
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ClockRight.Data;
using ClockRight.Models;
using ClockRight.Services;

namespace ClockRight.Controllers
{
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

        // Display weekly schedules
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

        // GET: Display employee assignment form
        [HttpGet]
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

        // POST: Assign employee with conflict and rest validation
        [HttpPost]
        [ValidateAntiForgeryToken]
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
    }
}
