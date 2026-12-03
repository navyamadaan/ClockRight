using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ClockRight.Controllers;
[Authorize(Roles = "Manager")]
public class EmployeeController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}