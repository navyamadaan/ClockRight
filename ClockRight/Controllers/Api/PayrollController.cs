using ClockRight.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClockRight.Controllers.Api;

[ApiController]
[Route("api/payroll")]
[Authorize(Roles = "PayrollAdmin,Manager")]
public class PayrollController : ControllerBase
{
    private readonly PayrollService _payrollService;

    public PayrollController(PayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    [HttpPost("process/{payPeriodId:int}")]
    public async Task<IActionResult> ProcessPayroll(int payPeriodId)
    {
        try
        {
            var results =
                await _payrollService.ProcessPayPeriodAsync(payPeriodId);

            return Ok(results);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}