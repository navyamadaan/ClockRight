namespace ClockRight.DTOs;

public sealed record EmployeeShiftResponse(
    int ShiftId,
    int AssignmentId,
    int EmployeeId,
    string EmployeeName,
    int PositionId,
    string PositionName,
    DateTime StartTime,
    DateTime EndTime);