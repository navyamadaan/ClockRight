
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ClockRight.Data;
using ClockRight.Models;
using System.Security.Claims;

namespace ClockRight.Controllers
{
    [Authorize]
    public class TimeOffController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TimeOffController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Managers view all time-off requests
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Index()
        {
            var requests = await _context
                .Set<TimeOffRequest>()
                .Include(r => r.Employee)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            return View(requests);
        }

        // Employee request form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Submit time-off request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            DateOnly startDate,
            DateOnly endDate,
            string? reason)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var employee = await _context.Employees
                .FirstOrDefaultAsync(e =>
                    e.UserId == userId && e.IsActive);

            if (employee == null)
            {
                ModelState.AddModelError("",
                    "No active employee profile is linked to your account.");
                return View();
            }

            if (startDate < DateOnly.FromDateTime(DateTime.Today)
                || endDate < startDate)
            {
                ModelState.AddModelError("",
                    "Please select a valid date range.");
                return View();
            }

            if (reason?.Length > 250)
            {
                ModelState.AddModelError("",
                    "Reason must be 250 characters or less.");
                return View();
            }

            bool existingRequest =
                await _context.Set<TimeOffRequest>()
                .AnyAsync(r =>
                    r.EmployeeId == employee.Id &&
                    (r.Status == RequestStatus.Pending ||
                     r.Status == RequestStatus.Approved) &&
                    r.StartDate <= endDate &&
                    r.EndDate >= startDate);

            if (existingRequest)
            {
                ModelState.AddModelError("",
                    "You already have a pending or approved request for these dates.");
                return View();
            }

            var request = new TimeOffRequest
            {
                EmployeeId = employee.Id,
                StartDate = startDate,
                EndDate = endDate,
                Reason = reason,
                Status = RequestStatus.Pending,
                RequestedAt = DateTime.UtcNow
            };

            _context.Set<TimeOffRequest>().Add(request);
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Time-off request submitted successfully!";

            return RedirectToAction(nameof(Create));
        }

        // Manager approves a request
        [HttpPost]
        [Authorize(Roles = "Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.Set<TimeOffRequest>()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
                return NotFound();

            if (request.Status != RequestStatus.Pending)
            {
                TempData["Error"] =
                    "Only pending requests can be approved.";
                return RedirectToAction(nameof(Index));
            }

            request.Status = RequestStatus.Approved;
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Time-off request approved successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Manager denies a request
        [HttpPost]
        [Authorize(Roles = "Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deny(int id)
        {
            var request = await _context.Set<TimeOffRequest>()
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
                return NotFound();

            if (request.Status != RequestStatus.Pending)
            {
                TempData["Error"] =
                    "Only pending requests can be denied.";
                return RedirectToAction(nameof(Index));
            }

            request.Status = RequestStatus.Denied;
            await _context.SaveChangesAsync();

            TempData["Success"] =
                "Time-off request denied.";

            return RedirectToAction(nameof(Index));
        }
    }
}
