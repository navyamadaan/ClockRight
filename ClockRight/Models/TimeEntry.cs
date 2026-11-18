using System.ComponentModel.DataAnnotations.Schema;

namespace ClockRight.Models;

/// <summary>One clock-in/clock-out record, created through the Web API.</summary>
public class TimeEntry
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    /// <summary>The scheduled shift this punch belongs to, if any.</summary>
    public int? ShiftId { get; set; }
    public Shift? Shift { get; set; }

    public DateTime ClockIn { get; set; }

    /// <summary>Null while the employee is still clocked in.</summary>
    public DateTime? ClockOut { get; set; }

    [NotMapped]
    public bool IsOpen => ClockOut is null;

    [NotMapped]
    public decimal HoursWorked =>
        ClockOut is null ? 0m : Math.Round((decimal)(ClockOut.Value - ClockIn).TotalHours, 2);
}
