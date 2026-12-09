using ClockRight.Data;
using ClockRight.Models;
using ClockRight.DTOs;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Services;

public class PayrollService
{
    private readonly ApplicationDbContext _context;
    private readonly OvertimeCalculator _calculator;

    public PayrollService(
        ApplicationDbContext context,
        OvertimeCalculator calculator)
    {
        _context = context;
        _calculator = calculator;
    }

    public async Task<List<PayrollResultDto>> ProcessPayPeriodAsync(
        int payPeriodId)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var payPeriod = await _context.PayPeriods
            .FirstOrDefaultAsync(p => p.Id == payPeriodId);

        if (payPeriod == null)
            throw new InvalidOperationException("Pay period not found.");

        if (payPeriod.Status != PayPeriodStatus.Open)
            throw new InvalidOperationException(
                "This pay period has already been processed or is not open.");

        bool existingPayStubs = await _context.PayStubs
            .AnyAsync(p => p.PayPeriodId == payPeriodId);

        if (existingPayStubs)
            throw new InvalidOperationException(
                "Pay stubs already exist for this pay period.");

        var periodStart = payPeriod.StartDate.ToDateTime(TimeOnly.MinValue);
        var periodEnd = payPeriod.EndDate.AddDays(1)
            .ToDateTime(TimeOnly.MinValue);
        
        var statutoryHolidays = await _context.StatHolidays
            .Where(h =>
                h.Date >= payPeriod.StartDate &&
                h.Date <= payPeriod.EndDate)
            .ToListAsync();

        // Payroll must not be processed with unfinished clock entries.
        bool hasOpenEntries = await _context.TimeEntries
            .AnyAsync(t =>
                t.ClockOut == null &&
                t.ClockIn < periodEnd);

        if (hasOpenEntries)
            throw new InvalidOperationException(
                "There are open time entries. Complete clock-out records before processing payroll.");

        var entries = await _context.TimeEntries
            .Include(t => t.Employee)
            .Where(t =>
                t.ClockOut != null &&
                t.ClockIn < periodEnd &&
                t.ClockOut > periodStart)
            .ToListAsync();

        var results = new List<PayrollResultDto>();
        var payStubs = new List<PayStub>();

        var employeeGroups = entries
            .Where(t => t.Employee != null)
            .GroupBy(t => t.EmployeeId);

        foreach (var employeeGroup in employeeGroups)
        {
            var employee = employeeGroup.First().Employee!;

            decimal regularHours = 0;
            decimal overtimeHours = 0;
            decimal regularPay = 0;
            decimal overtimePay = 0;
            decimal holidayPay = 0m;
            
            
            // Split time into Monday-Sunday workweeks.
            var weekStart = periodStart.Date;

            // Move back to the Monday of the first workweek.
            int daysSinceMonday =
                ((int)weekStart.DayOfWeek + 6) % 7;

            weekStart = weekStart.AddDays(-daysSinceMonday);

            while (weekStart < periodEnd)
            {
                var weekEnd = weekStart.AddDays(7);

                decimal weeklyHours = 0;

                foreach (var entry in employeeGroup)
                {
                    var overlapStart = new[]
                    {
                        entry.ClockIn,
                        weekStart,
                        periodStart
                    }.Max();

                    var overlapEnd = new[]
                    {
                        entry.ClockOut!.Value,
                        weekEnd,
                        periodEnd
                    }.Min();

                    if (overlapEnd > overlapStart)
                    {
                        weeklyHours += (decimal)(
                            overlapEnd - overlapStart).TotalHours;
                    }
                }

                weeklyHours = Math.Round(
                    weeklyHours, 2, MidpointRounding.AwayFromZero);

                decimal weeklyRegularHours =
                    _calculator.CalculateRegularHours(weeklyHours);

                decimal weeklyOvertimeHours =
                    _calculator.CalculateOvertimeHours(weeklyHours);

                regularHours += weeklyRegularHours;
                overtimeHours += weeklyOvertimeHours;

                regularPay += _calculator.CalculateRegularPay(
                    weeklyHours, employee.HourlyRate);

                overtimePay += _calculator.CalculateOvertimePay(
                    weeklyHours, employee.HourlyRate);

                foreach (var holiday in statutoryHolidays)
                {
                    holidayPay += await CalculateHolidayPayAsync(
                        employee.Id,
                        employee.HourlyRate,
                        holiday.Date);
                }

                holidayPay = Math.Round(
                    holidayPay,
                    2,
                    MidpointRounding.AwayFromZero);
                
                weekStart = weekEnd;
            }

            regularPay = Math.Round(
                regularPay, 2, MidpointRounding.AwayFromZero);

            overtimePay = Math.Round(
                overtimePay, 2, MidpointRounding.AwayFromZero);

            regularHours = Math.Round(regularHours, 2);
            overtimeHours = Math.Round(overtimeHours, 2);

            decimal grossPay = regularPay + overtimePay + holidayPay;

            var result = new PayrollResultDto
            {
                EmployeeId = employee.Id,
                EmployeeName = employee.FullName,
                PayPeriodId = payPeriod.Id,
                RegularHours = regularHours,
                OvertimeHours = overtimeHours,
                HourlyRate = employee.HourlyRate,
                RegularPay = regularPay,
                OvertimePay = overtimePay,
                HolidayPay = holidayPay,
                GrossPay = grossPay
            };

            results.Add(result);

            payStubs.Add(new PayStub
            {
                EmployeeId = employee.Id,
                PayPeriodId = payPeriod.Id,
                RegularHours = regularHours,
                OvertimeHours = overtimeHours,
                HourlyRate = employee.HourlyRate,
                RegularPay = regularPay,
                OvertimePay = overtimePay,
                HolidayPay = holidayPay,
                GrossPay = grossPay,
                GeneratedAt = DateTime.UtcNow
            });
        }

        _context.PayStubs.AddRange(payStubs);

        payPeriod.Status = PayPeriodStatus.Processed;
        payPeriod.ProcessedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return results;
    }
    
    private async Task<decimal> CalculateHolidayPayAsync(
    int employeeId,
    decimal hourlyRate,
    DateOnly holidayDate)
{
    // Find Monday of the week containing the statutory holiday.
    var holidayWeekStart = holidayDate.ToDateTime(TimeOnly.MinValue);

    int daysSinceMonday =
        ((int)holidayWeekStart.DayOfWeek + 6) % 7;

    holidayWeekStart = holidayWeekStart.AddDays(-daysSinceMonday);

    // Four workweeks before the holiday's workweek.
    var lookbackStart = holidayWeekStart.AddDays(-28);
    var lookbackEnd = holidayWeekStart;

    var entries = await _context.TimeEntries
        .Where(t =>
            t.EmployeeId == employeeId &&
            t.ClockOut != null &&
            t.ClockIn < lookbackEnd &&
            t.ClockOut > lookbackStart)
        .ToListAsync();

    decimal totalRegularWages = 0m;

    // Calculate regular wages week by week.
    for (var weekStart = lookbackStart;
         weekStart < lookbackEnd;
         weekStart = weekStart.AddDays(7))
    {
        var weekEnd = weekStart.AddDays(7);

        decimal weeklyHours = 0m;

        foreach (var entry in entries)
        {
            var overlapStart = new[]
            {
                entry.ClockIn,
                weekStart,
                lookbackStart
            }.Max();

            var overlapEnd = new[]
            {
                entry.ClockOut!.Value,
                weekEnd,
                lookbackEnd
            }.Min();

            if (overlapEnd > overlapStart)
            {
                weeklyHours += (decimal)(
                    overlapEnd - overlapStart).TotalHours;
            }
        }

        weeklyHours = Math.Round(
            weeklyHours,
            2,
            MidpointRounding.AwayFromZero);

        // Ontario regular wages exclude overtime wages.
        decimal regularHours = Math.Min(weeklyHours, 44m);

        totalRegularWages += regularHours * hourlyRate;
    }

    // Simplified formula: regular wages / 20.
    return Math.Round(
        totalRegularWages / 20m,
        2,
        MidpointRounding.AwayFromZero);
}
}