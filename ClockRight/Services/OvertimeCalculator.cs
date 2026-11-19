namespace ClockRight.Services;

public class OvertimeCalculator
{
    private const decimal OvertimeThreshold = 44m;
    private const decimal OvertimeMultiplier = 1.5m;

    public decimal CalculateRegularHours(decimal hoursWorked)
    {
        ValidateHours(hoursWorked);

        return Math.Min(hoursWorked, OvertimeThreshold);
    }

    public decimal CalculateOvertimeHours(decimal hoursWorked)
    {
        ValidateHours(hoursWorked);

        return Math.Max(0, hoursWorked - OvertimeThreshold);
    }

    public decimal CalculateGrossPay(
        decimal hoursWorked,
        decimal hourlyRate)
    {
        ValidateHours(hoursWorked);

        if (hourlyRate < 0)
            throw new ArgumentOutOfRangeException(
                nameof(hourlyRate),
                "Hourly rate cannot be negative.");

        decimal regularHours =
            CalculateRegularHours(hoursWorked);

        decimal overtimeHours =
            CalculateOvertimeHours(hoursWorked);

        decimal regularPay = regularHours * hourlyRate;

        decimal overtimePay =
            overtimeHours * hourlyRate * OvertimeMultiplier;

        return regularPay + overtimePay;
    }

    private static void ValidateHours(decimal hoursWorked)
    {
        if (hoursWorked < 0)
            throw new ArgumentOutOfRangeException(
                nameof(hoursWorked),
                "Hours worked cannot be negative.");
    }
}