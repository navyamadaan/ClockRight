using System.ComponentModel.DataAnnotations;

namespace ClockRight.DTOs;

public sealed record ClockInRequest(
    [Range(1, int.MaxValue)] int EmployeeId,
    int? ShiftId = null);

public sealed record ClockOutRequest(
    [Range(1, int.MaxValue)] int EmployeeId);

public sealed record TimeEntryResponse(
    int Id,
    int EmployeeId,
    string EmployeeName,
    string PositionName,
    int? ShiftId,
    DateTime ClockIn,
    DateTime? ClockOut,
    double? HoursWorked);