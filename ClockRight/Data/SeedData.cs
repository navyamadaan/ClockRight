using ClockRight.Models;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Data;

/// <summary>
/// Demo data that every teammate gets after running "dotnet ef database update".
/// All values are fixed (no DateTime.Now) – EF Core requires seed data to be constant.
///
/// Built-in demo scenarios:
///  * Marcus Lee (Id 2) worked 48 hours in the week of Nov 16 -> overtime calculation demo
///  * Marcus and Emily are each scheduled 6 x 8h the week of Nov 23 -> 48h, overtime warning demo
///  * Aisha Khan (Id 8) closes Fri Nov 27 at 22:00 and opens Sat Nov 28 at 06:00 -> rest-period demo
///  * Jordan Smith (Id 3) has APPROVED time off on Sat Nov 28 -> scheduling him that day must be blocked
///  * Sun cashier open + Mon/Sat/Sun supervisor close are unassigned -> "open shifts" to fill
///  * Marcus has an OPEN swap request for his Sat Nov 28 shift
/// </summary>
public static class SeedData
{
    // Monday of the scheduled demo week
    private static readonly DateTime WeekStart = new(2026, 11, 23);
    // Monday of the previous week (time entries already worked)
    private static readonly DateTime PrevWeekStart = new(2026, 11, 16);
    private static readonly DateTime SeededAt = new(2026, 11, 16, 9, 0, 0);

    // Shift "slots" generated for each day of the week: (position, start hour, end hour)
    private static readonly (int PositionId, int Start, int End)[] DailySlots =
    {
        (1, 6, 14),  // slot 0: Cashier open
        (1, 14, 22), // slot 1: Cashier close
        (2, 6, 14),  // slot 2: Cook open
        (2, 14, 22), // slot 3: Cook close
        (3, 6, 14),  // slot 4: Supervisor open
        (3, 14, 22), // slot 5: Supervisor close
    };

    private static int ShiftId(int day, int slot) => day * DailySlots.Length + slot + 1;

    public static void Seed(ModelBuilder b)
    {
        // ---------- Positions ----------
        b.Entity<Position>().HasData(
            new Position { Id = 1, Name = "Cashier", Description = "Front counter and payments" },
            new Position { Id = 2, Name = "Cook", Description = "Kitchen and food preparation" },
            new Position { Id = 3, Name = "Supervisor", Description = "Runs the shift, handles cash-outs and escalations" });

        // ---------- Employees ----------
        b.Entity<Employee>().HasData(
            new Employee { Id = 1, FirstName = "Priya",  LastName = "Sharma",   Email = "priya.sharma@clockright.test",   Phone = "905-555-0101", HourlyRate = 24.00m, HireDate = new DateOnly(2022, 3, 14) },
            new Employee { Id = 2, FirstName = "Marcus", LastName = "Lee",      Email = "marcus.lee@clockright.test",     Phone = "905-555-0102", HourlyRate = 18.00m, HireDate = new DateOnly(2024, 6, 1) },
            new Employee { Id = 3, FirstName = "Jordan", LastName = "Smith",    Email = "jordan.smith@clockright.test",   Phone = "905-555-0103", HourlyRate = 18.00m, HireDate = new DateOnly(2025, 1, 20) },
            new Employee { Id = 4, FirstName = "Sofia",  LastName = "Martinez", Email = "sofia.martinez@clockright.test", Phone = "905-555-0104", HourlyRate = 18.50m, HireDate = new DateOnly(2024, 9, 9) },
            new Employee { Id = 5, FirstName = "Daniel", LastName = "Okafor",   Email = "daniel.okafor@clockright.test",  Phone = "905-555-0105", HourlyRate = 20.00m, HireDate = new DateOnly(2023, 5, 2) },
            new Employee { Id = 6, FirstName = "Emily",  LastName = "Chen",     Email = "emily.chen@clockright.test",     Phone = "905-555-0106", HourlyRate = 19.50m, HireDate = new DateOnly(2024, 2, 12) },
            new Employee { Id = 7, FirstName = "Liam",   LastName = "Brown",    Email = "liam.brown@clockright.test",     Phone = "905-555-0107", HourlyRate = 19.00m, HireDate = new DateOnly(2025, 8, 18) },
            new Employee { Id = 8, FirstName = "Aisha",  LastName = "Khan",     Email = "aisha.khan@clockright.test",     Phone = "905-555-0108", HourlyRate = 23.00m, HireDate = new DateOnly(2021, 11, 1) });

        // ---------- Qualifications ----------
        // Supervisors can also cover the cash; Liam is cross-trained as cashier + cook
        b.Entity<Qualification>().HasData(
            new Qualification { EmployeeId = 1, PositionId = 3, QualifiedOn = new DateOnly(2022, 3, 14) },
            new Qualification { EmployeeId = 1, PositionId = 1, QualifiedOn = new DateOnly(2022, 3, 14) },
            new Qualification { EmployeeId = 2, PositionId = 1, QualifiedOn = new DateOnly(2024, 6, 1) },
            new Qualification { EmployeeId = 3, PositionId = 1, QualifiedOn = new DateOnly(2025, 1, 20) },
            new Qualification { EmployeeId = 4, PositionId = 1, QualifiedOn = new DateOnly(2024, 9, 9) },
            new Qualification { EmployeeId = 5, PositionId = 2, QualifiedOn = new DateOnly(2023, 5, 2) },
            new Qualification { EmployeeId = 6, PositionId = 2, QualifiedOn = new DateOnly(2024, 2, 12) },
            new Qualification { EmployeeId = 7, PositionId = 2, QualifiedOn = new DateOnly(2025, 8, 18) },
            new Qualification { EmployeeId = 7, PositionId = 1, QualifiedOn = new DateOnly(2025, 10, 1) },
            new Qualification { EmployeeId = 8, PositionId = 3, QualifiedOn = new DateOnly(2021, 11, 1) },
            new Qualification { EmployeeId = 8, PositionId = 1, QualifiedOn = new DateOnly(2021, 11, 1) });

        // ---------- Shifts: Mon Nov 23 – Sun Nov 29, 2026 (6 per day = 42 shifts) ----------
        var shifts = new List<Shift>();
        for (int day = 0; day < 7; day++)
        {
            for (int slot = 0; slot < DailySlots.Length; slot++)
            {
                var (positionId, start, end) = DailySlots[slot];
                var date = WeekStart.AddDays(day);
                shifts.Add(new Shift
                {
                    Id = ShiftId(day, slot),
                    PositionId = positionId,
                    StartTime = date.AddHours(start),
                    EndTime = date.AddHours(end),
                    RequiredStaff = 1
                });
            }
        }
        b.Entity<Shift>().HasData(shifts);

        // ---------- Shift assignments: (day 0 = Mon ... 6 = Sun, slot, employee) ----------
        var plan = new List<(int Day, int Slot, int EmployeeId)>();
        for (int d = 0; d <= 5; d++) plan.Add((d, 0, 2));   // Marcus: cashier open Mon–Sat = 48h
        for (int d = 0; d <= 3; d++) plan.Add((d, 1, 3));   // Jordan: cashier close Mon–Thu
        for (int d = 4; d <= 6; d++) plan.Add((d, 1, 4));   // Sofia: cashier close Fri–Sun
        for (int d = 0; d <= 4; d++) plan.Add((d, 2, 5));   // Daniel: cook open Mon–Fri
        for (int d = 5; d <= 6; d++) plan.Add((d, 2, 6));   // Emily: cook open Sat–Sun
        for (int d = 0; d <= 3; d++) plan.Add((d, 3, 6));   // Emily: cook close Mon–Thu
        for (int d = 4; d <= 6; d++) plan.Add((d, 3, 7));   // Liam: cook close Fri–Sun
        for (int d = 0; d <= 4; d++) plan.Add((d, 4, 1));   // Priya: supervisor open Mon–Fri
        for (int d = 5; d <= 6; d++) plan.Add((d, 4, 8));   // Aisha: supervisor open Sat–Sun
        for (int d = 1; d <= 4; d++) plan.Add((d, 5, 8));   // Aisha: supervisor close Tue–Fri
        // Left unassigned on purpose ("open shifts" to fill): Sun cashier open,
        // Mon / Sat / Sun supervisor close

        b.Entity<ShiftAssignment>().HasData(plan.Select((p, i) => new ShiftAssignment
        {
            Id = i + 1,
            ShiftId = ShiftId(p.Day, p.Slot),
            EmployeeId = p.EmployeeId,
            AssignedAt = SeededAt
        }));

        // ---------- Swap request: Marcus offers his Sat cashier-open shift ----------
        int marcusSaturdayAssignmentId = plan.FindIndex(p => p.Day == 5 && p.Slot == 0 && p.EmployeeId == 2) + 1;
        b.Entity<SwapRequest>().HasData(new SwapRequest
        {
            Id = 1,
            ShiftAssignmentId = marcusSaturdayAssignmentId,
            RequestedById = 2,
            Status = SwapStatus.Open,
            CreatedAt = new DateTime(2026, 11, 17, 18, 30, 0)
        });

        // ---------- Time-off requests ----------
        b.Entity<TimeOffRequest>().HasData(
            new TimeOffRequest { Id = 1, EmployeeId = 3, StartDate = new DateOnly(2026, 11, 28), EndDate = new DateOnly(2026, 11, 28), Reason = "Family event", Status = RequestStatus.Approved, RequestedAt = new DateTime(2026, 11, 10, 12, 0, 0) },
            new TimeOffRequest { Id = 2, EmployeeId = 5, StartDate = new DateOnly(2026, 12, 4), EndDate = new DateOnly(2026, 12, 6), Reason = "Out of town", Status = RequestStatus.Pending, RequestedAt = new DateTime(2026, 11, 15, 9, 30, 0) });

        // ---------- Time entries for the previous week (Nov 16–22) ----------
        var entries = new List<TimeEntry>();
        int entryId = 1;
        // Marcus: 6 x 8h = 48h -> 4 overtime hours
        for (int d = 0; d <= 5; d++)
        {
            var date = PrevWeekStart.AddDays(d);
            entries.Add(new TimeEntry { Id = entryId++, EmployeeId = 2, ClockIn = date.AddHours(6), ClockOut = date.AddHours(14) });
        }
        // Jordan: 4 x 8h = 32h -> no overtime
        for (int d = 0; d <= 3; d++)
        {
            var date = PrevWeekStart.AddDays(d);
            entries.Add(new TimeEntry { Id = entryId++, EmployeeId = 3, ClockIn = date.AddHours(14), ClockOut = date.AddHours(22) });
        }
        // Daniel: 5 x 8h, one day 15 minutes late -> 39.75h
        for (int d = 0; d <= 4; d++)
        {
            var date = PrevWeekStart.AddDays(d);
            var clockIn = d == 2 ? date.AddHours(6).AddMinutes(15) : date.AddHours(6);
            entries.Add(new TimeEntry { Id = entryId++, EmployeeId = 5, ClockIn = clockIn, ClockOut = date.AddHours(14) });
        }
        b.Entity<TimeEntry>().HasData(entries);

        // ---------- Pay periods (bi-weekly, Monday–Sunday) ----------
        b.Entity<PayPeriod>().HasData(
            new PayPeriod { Id = 1, StartDate = new DateOnly(2026, 11, 16), EndDate = new DateOnly(2026, 11, 29), Status = PayPeriodStatus.Open },
            new PayPeriod { Id = 2, StartDate = new DateOnly(2026, 11, 30), EndDate = new DateOnly(2026, 12, 13), Status = PayPeriodStatus.Open },
            new PayPeriod { Id = 3, StartDate = new DateOnly(2026, 12, 14), EndDate = new DateOnly(2026, 12, 27), Status = PayPeriodStatus.Open });

        // ---------- Ontario public holidays ----------
        b.Entity<StatHoliday>().HasData(
            new StatHoliday { Id = 1, Name = "Christmas Day",  Date = new DateOnly(2026, 12, 25) },
            new StatHoliday { Id = 2, Name = "Boxing Day",     Date = new DateOnly(2026, 12, 26) },
            new StatHoliday { Id = 3, Name = "New Year's Day", Date = new DateOnly(2027, 1, 1) },
            new StatHoliday { Id = 4, Name = "Family Day",     Date = new DateOnly(2027, 2, 15) },
            new StatHoliday { Id = 5, Name = "Good Friday",    Date = new DateOnly(2027, 3, 26) });
    }
}
