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

    public decimal CalculateRegularPay(
        decimal hoursWorked,
        decimal hourlyRate)
    {
        ValidateInputs(hoursWorked, hourlyRate);

        return CalculateRegularHours(hoursWorked) * hourlyRate;
    }

    public decimal CalculateOvertimePay(
        decimal hoursWorked,
        decimal hourlyRate)
    {
        ValidateInputs(hoursWorked, hourlyRate);

        return CalculateOvertimeHours(hoursWorked)
               * hourlyRate * OvertimeMultiplier;
    }

    public decimal CalculateGrossPay(
        decimal hoursWorked,
        decimal hourlyRate)
    {
        return CalculateRegularPay(hoursWorked, hourlyRate)
               + CalculateOvertimePay(hoursWorked, hourlyRate);
    }

    private static void ValidateInputs(
        decimal hoursWorked,
        decimal hourlyRate)
    {
        ValidateHours(hoursWorked);

        if (hourlyRate < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hourlyRate),
                "Hourly rate cannot be negative.");
        }
    }

    private static void ValidateHours(decimal hoursWorked)
    {
        if (hoursWorked < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(hoursWorked),
                "Hours worked cannot be negative.");
        }
    }
}