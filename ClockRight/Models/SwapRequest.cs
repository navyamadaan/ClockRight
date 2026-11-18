using System.ComponentModel.DataAnnotations;

namespace ClockRight.Models;

/// <summary>
/// An employee offering one of their assigned shifts to a coworker.
/// Flow: Open -> Accepted (coworker) -> Approved/Rejected (manager).
/// </summary>
public class SwapRequest
{
    public int Id { get; set; }

    /// <summary>The assignment being given away.</summary>
    public int ShiftAssignmentId { get; set; }
    public ShiftAssignment? ShiftAssignment { get; set; }

    public int RequestedById { get; set; }
    public Employee? RequestedBy { get; set; }

    /// <summary>Coworker who accepted; null while the request is Open.</summary>
    public int? AcceptedById { get; set; }
    public Employee? AcceptedBy { get; set; }

    public SwapStatus Status { get; set; } = SwapStatus.Open;

    public DateTime CreatedAt { get; set; }
    public DateTime? DecidedAt { get; set; }

    [MaxLength(250)]
    public string? ManagerNote { get; set; }
}
