using ClockRight.Data;
using ClockRight.Models;
using ClockRight.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Controllers;

[Authorize(Roles = "Manager")]
public class ManagerDashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public ManagerDashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var dashboard = new ManagerDashboardViewModel
        {
            TotalEmployees = await _context.Employees
                .CountAsync(e => e.IsActive),

            UpcomingShifts = await _context.Shifts
                .CountAsync(s => s.StartTime >= DateTime.Now),

            PendingTimeOffRequests = await _context.TimeOffRequests
                .CountAsync(r => r.Status == RequestStatus.Pending)
        };

        return View(dashboard);
    }
}