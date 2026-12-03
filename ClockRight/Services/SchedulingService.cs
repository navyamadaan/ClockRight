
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

        public async Task<bool> HasOverlappingShiftAsync(
            int employeeId, Shift newShift)
        {
            return await _context.ShiftAssignments
                .AnyAsync(a =>
                    a.EmployeeId == employeeId &&
                    a.ShiftId != newShift.Id &&
                    a.Shift.StartTime < newShift.EndTime &&
                    a.Shift.EndTime > newShift.StartTime);
        }
    }
}
