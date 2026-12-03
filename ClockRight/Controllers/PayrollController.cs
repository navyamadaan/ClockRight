using ClockRight.Data;
using ClockRight.Models.ViewModels;
using ClockRight.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClockRight.Controllers;

[Authorize(Roles = "PayrollAdmin,Manager")]
public class PayrollController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PayrollService _payrollService;

    public PayrollController(
        ApplicationDbContext context,
        PayrollService payrollService)
    {
        _context = context;
        _payrollService = payrollService;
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
    
    
    // POST: /Payroll/Process/1  – process a pay period from the web page
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Process(int id)
    {
        try
        {
            var results = await _payrollService.ProcessPayPeriodAsync(id);

            TempData["Success"] =
                $"Pay period processed: {results.Count} pay stub(s) generated.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}