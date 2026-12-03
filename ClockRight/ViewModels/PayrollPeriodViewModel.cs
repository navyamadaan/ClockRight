namespace ClockRight.Models.ViewModels;

public class PayrollPeriodViewModel
{
    public int Id { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public PayPeriodStatus Status { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public int EmployeeCount { get; set; }

    public decimal TotalGrossPay { get; set; }
}