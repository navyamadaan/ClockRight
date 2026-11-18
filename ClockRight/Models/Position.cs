using System.ComponentModel.DataAnnotations;

namespace ClockRight.Models;

/// <summary>A job role such as Cashier, Cook or Supervisor. Every shift requires one position.</summary>
public class Position
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; }

    public ICollection<Qualification> Qualifications { get; set; } = new List<Qualification>();
    public ICollection<Shift> Shifts { get; set; } = new List<Shift>();
}
