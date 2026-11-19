using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ClockRight.Controllers;

[Authorize(Roles = "Employee")]
public class TimeEntriesController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}