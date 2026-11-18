using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClockRight.Models;

public class Shift
{
    public int Id { get; set; }

    [Display(Name = "Position")]
    public int PositionId { get; set; }
    public Position? Position { get; set; }

    [Display(Name = "Start")]
    public DateTime StartTime { get; set; }

    [Display(Name = "End")]
    public DateTime EndTime { get; set; }

    /// <summary>How many employees this shift needs (capacity check).</summary>
    [Range(1, 20)]
    [Display(Name = "Staff Needed")]
    public int RequiredStaff { get; set; } = 1;

    [MaxLength(250)]
    public string? Notes { get; set; }

    [NotMapped]
    public double Hours => (EndTime - StartTime).TotalHours;

    public ICollection<ShiftAssignment> Assignments { get; set; } = new List<ShiftAssignment>();
}
