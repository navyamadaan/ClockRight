namespace ClockRight.DTOs;

public class PayrollResultDto
{
    public int EmployeeId { get; set; }

    public string EmployeeName { get; set; } = string.Empty;

    public int PayPeriodId { get; set; }

    public decimal RegularHours { get; set; }

    public decimal OvertimeHours { get; set; }

    public decimal HourlyRate { get; set; }

    public decimal RegularPay { get; set; }

    public decimal OvertimePay { get; set; }

    public decimal HolidayPay { get; set; }

    public decimal GrossPay { get; set; }
    
    
}