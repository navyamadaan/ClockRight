namespace ClockRight.Models.ViewModels;

public class PayrollDetailsViewModel
{
    public int PayPeriodId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public PayPeriodStatus Status { get; set; }

    public DateTime? ProcessedAt { get; set; }

    public List<PayStub> PayStubs { get; set; } = new();

    public decimal TotalRegularPay =>
        PayStubs.Sum(p => p.RegularPay);

    public decimal TotalOvertimePay =>
        PayStubs.Sum(p => p.OvertimePay);

    public decimal TotalHolidayPay =>
        PayStubs.Sum(p => p.HolidayPay);

    public decimal TotalGrossPay =>
        PayStubs.Sum(p => p.GrossPay);
}