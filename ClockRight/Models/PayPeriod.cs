namespace ClockRight.Models;

/// <summary>A bi-weekly pay period (two work weeks, Monday to Sunday).</summary>
public class PayPeriod
{
    public int Id { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public PayPeriodStatus Status { get; set; } = PayPeriodStatus.Open;

    public DateTime? ProcessedAt { get; set; }

    public ICollection<PayStub> PayStubs { get; set; } = new List<PayStub>();
}
