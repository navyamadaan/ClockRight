using System.ComponentModel.DataAnnotations;

namespace ClockRight.Models;

public class TimeOffRequest
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    [Display(Name = "From")]
    public DateOnly StartDate { get; set; }

    [Display(Name = "To")]
    public DateOnly EndDate { get; set; }

    [MaxLength(250)]
    public string? Reason { get; set; }

    public RequestStatus Status { get; set; } = RequestStatus.Pending;

    public DateTime RequestedAt { get; set; }
}
