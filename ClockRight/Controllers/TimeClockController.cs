using Microsoft.AspNetCore.Mvc;

namespace ClockRight.Controllers;

public class TimeClockController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}