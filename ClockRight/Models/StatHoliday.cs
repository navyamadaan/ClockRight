using System.ComponentModel.DataAnnotations;

namespace ClockRight.Models;

/// <summary>Ontario public holidays, used for statutory holiday pay.</summary>
public class StatHoliday
{
    public int Id { get; set; }

    [Required, MaxLength(60)]
    public string Name { get; set; } = string.Empty;

    public DateOnly Date { get; set; }
}
