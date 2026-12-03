using ClockRight.Data;
using ClockRight.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Controllers;

[Authorize(Roles = "PayrollAdmin,Manager")]
public class PayrollController : Controller
{
    private readonly ApplicationDbContext _context;

    public PayrollController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Payroll/Index
    public async Task<IActionResult> Index()
    {
        var periods = await _context.PayPeriods
            .AsNoTracking()
            .Include(p => p.PayStubs)
            .OrderByDescending(p => p.StartDate)
            .Select(p => new PayrollPeriodViewModel
            {
                Id = p.Id,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Status = p.Status,
                ProcessedAt = p.ProcessedAt,
                EmployeeCount = p.PayStubs.Count,
                TotalGrossPay = p.PayStubs.Sum(
                    s => (decimal?)s.GrossPay) ?? 0m
            })
            .ToListAsync();

        return View(periods);
    }

    // GET: /Payroll/Details/1
    public async Task<IActionResult> Details(int id)
    {
        var period = await _context.PayPeriods
            .AsNoTracking()
            .Include(p => p.PayStubs)
                .ThenInclude(s => s.Employee)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (period == null)
            return NotFound();

        var model = new PayrollDetailsViewModel
        {
            PayPeriodId = period.Id,
            StartDate = period.StartDate,
            EndDate = period.EndDate,
            Status = period.Status,
            ProcessedAt = period.ProcessedAt,
            PayStubs = period.PayStubs
                .OrderBy(s => s.Employee!.LastName)
                .ThenBy(s => s.Employee!.FirstName)
                .ToList()
        };

        return View(model);
    }
}