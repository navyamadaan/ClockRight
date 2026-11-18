using System.ComponentModel.DataAnnotations.Schema;

namespace ClockRight.Models;

/// <summary>Generated when a pay period is processed: one per employee per period.</summary>
public class PayStub
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public int PayPeriodId { get; set; }
    public PayPeriod? PayPeriod { get; set; }

    [Column(TypeName = "decimal(6,2)")]
    public decimal RegularHours { get; set; }

    [Column(TypeName = "decimal(6,2)")]
    public decimal OvertimeHours { get; set; }

    /// <summary>Rate copied at the time of processing, so later raises don't change old stubs.</summary>
    [Column(TypeName = "decimal(10,2)")]
    public decimal HourlyRate { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal RegularPay { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal OvertimePay { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal HolidayPay { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal GrossPay { get; set; }

    public DateTime GeneratedAt { get; set; }
}
