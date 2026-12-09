using ClockRight.Models;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Data;

/// <summary>
/// Creates demo shifts for today and the next 6 days (8 AM – 8 PM) so clock-in
/// can be shown live. Marcus is assigned to the cashier shift; the cook and
/// supervisor shifts are left open so a manager can demo assigning them.
/// Safe to run on every startup: days that already have demo shifts are skipped.
/// </summary>
public static class DemoShiftSeeder
{
    private const string DemoNote = "Demo shift";

    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();

        var marcus = await db.Employees
            .FirstOrDefaultAsync(e => e.Email == "marcus.lee@clockright.test");

        if (marcus == null)
            return;

        var today = DateTime.Today;

        for (int day = 0; day < 7; day++)
        {
            var date = today.AddDays(day);
            var nextDate = date.AddDays(1);

            bool alreadySeeded = await db.Shifts.AnyAsync(s =>
                s.Notes == DemoNote &&
                s.StartTime >= date &&
                s.StartTime < nextDate);

            if (alreadySeeded)
                continue;

            var cashierShift = NewShift(1, date);    // Cashier
            var cookShift = NewShift(2, date);       // Cook
            var supervisorShift = NewShift(3, date); // Supervisor

            db.Shifts.AddRange(cashierShift, cookShift, supervisorShift);
            await db.SaveChangesAsync();

            db.ShiftAssignments.Add(new ShiftAssignment
            {
                ShiftId = cashierShift.Id,
                EmployeeId = marcus.Id,
                AssignedAt = DateTime.UtcNow
            });

            await db.SaveChangesAsync();
        }
    }

    private static Shift NewShift(int positionId, DateTime date) => new()
    {
        PositionId = positionId,
        StartTime = date.AddHours(8),
        EndTime = date.AddHours(20),
        RequiredStaff = 1,
        Notes = DemoNote
    };
}