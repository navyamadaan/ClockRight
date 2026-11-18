using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClockRight.Models;

public class Employee
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone, MaxLength(20)]
    public string? Phone { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 500)]
    [Display(Name = "Hourly Rate")]
    public decimal HourlyRate { get; set; }

    [Display(Name = "Hire Date")]
    public DateOnly HireDate { get; set; }

    /// <summary>Soft delete: inactive employees keep their payroll history.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Optional link to the ASP.NET Identity login (AspNetUsers.Id).</summary>
    [MaxLength(450)]
    public string? UserId { get; set; }

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Qualification> Qualifications { get; set; } = new List<Qualification>();
    public ICollection<ShiftAssignment> ShiftAssignments { get; set; } = new List<ShiftAssignment>();
    public ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public ICollection<TimeOffRequest> TimeOffRequests { get; set; } = new List<TimeOffRequest>();
    public ICollection<PayStub> PayStubs { get; set; } = new List<PayStub>();
}