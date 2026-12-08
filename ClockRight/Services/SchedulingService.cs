
using ClockRight.Data;
using ClockRight.Models;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Services
{
    public class SchedulingService
    {
        private readonly ApplicationDbContext _context;

        public SchedulingService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Check for overlapping shifts
        public async Task<bool> HasOverlappingShiftAsync(
            int employeeId, Shift newShift)
        {
            return await _context.ShiftAssignments
                .AnyAsync(a =>
                    a.EmployeeId == employeeId &&
                    a.ShiftId != newShift.Id &&
                    a.Shift != null &&
                    a.Shift.StartTime < newShift.EndTime &&
                    a.Shift.EndTime > newShift.StartTime);
        }

        // Check if employee has less than 8 hours of rest
        public async Task<bool> HasInsufficientRestAsync(
            int employeeId, Shift newShift)
        {
            const int minimumRestHours = 8;

            return await _context.ShiftAssignments
                .AnyAsync(a =>
                    a.EmployeeId == employeeId &&
                    a.ShiftId != newShift.Id &&
                    a.Shift != null &&
                    (
                        (a.Shift.EndTime <= newShift.StartTime &&
                         a.Shift.EndTime >
                            newShift.StartTime.AddHours(-minimumRestHours))
                        ||
                        (a.Shift.StartTime >= newShift.EndTime &&
                         a.Shift.StartTime <
                            newShift.EndTime.AddHours(minimumRestHours))
                    ));
        }
    }
}
