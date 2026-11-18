namespace ClockRight.Models;

/// <summary>
/// Join table: which positions an employee is qualified to work.
/// Used by the shift swap qualification check.
/// </summary>
public class Qualification
{
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public int PositionId { get; set; }
    public Position? Position { get; set; }

    public DateOnly QualifiedOn { get; set; }
}
