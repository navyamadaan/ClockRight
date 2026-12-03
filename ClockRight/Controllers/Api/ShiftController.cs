using ClockRight.Data;
using ClockRight.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class ShiftsController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<EmployeeShiftResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<EmployeeShiftResponse>>> GetShifts(
        [FromQuery] int? employeeId,
        CancellationToken cancellationToken)
    {
        if (!employeeId.HasValue || employeeId.Value <= 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Missing or invalid employeeId",
                Detail = "Provide a positive integer query parameter: GET /api/shifts?employeeId=1",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var employeeExists = await db.Employees
            .AsNoTracking()
            .AnyAsync(e => e.Id == employeeId.Value, cancellationToken);

        if (!employeeExists)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Employee not found",
                Detail = $"No employee found with ID {employeeId.Value}.",
                Status = StatusCodes.Status404NotFound
            });
        }

        var assignments = await db.ShiftAssignments
            .AsNoTracking()
            .Where(sa => sa.EmployeeId == employeeId.Value)
            .Include(sa => sa.Employee)
            .Include(sa => sa.Shift)
                .ThenInclude(s => s.Position)
            .OrderBy(sa => sa.Shift.StartTime)
            .ToListAsync(cancellationToken);

        var shifts = assignments.Select(sa =>
        {
            var employeeName = sa.Employee is not null
                ? sa.Employee.FullName
                : $"Employee #{sa.EmployeeId}";

            var positionName = sa.Shift?.Position?.Name ?? "Unassigned Position";

            return new EmployeeShiftResponse(
                ShiftId: sa.ShiftId,
                AssignmentId: sa.Id,
                EmployeeId: sa.EmployeeId,
                EmployeeName: employeeName,
                PositionId: sa.Shift?.PositionId ?? 0,
                PositionName: positionName,
                StartTime: sa.Shift?.StartTime ?? default,
                EndTime: sa.Shift?.EndTime ?? default);
        });

        return Ok(shifts);
    }
}