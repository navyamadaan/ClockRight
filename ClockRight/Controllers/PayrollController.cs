using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace ClockRight.Controllers;

[Authorize(Roles = "PayrollAdmin")]
public class PayrollController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}