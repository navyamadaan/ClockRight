namespace ClockRight.Models;

/// <summary>An employee scheduled to work a shift.</summary>
public class ShiftAssignment
{
    public int Id { get; set; }

    public int ShiftId { get; set; }
    public Shift? Shift { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public DateTime AssignedAt { get; set; }
}
