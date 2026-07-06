using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class FreightRatesController : Controller
    {
        private readonly RoutePayDbContext _context;

        public FreightRatesController(RoutePayDbContext context)
        {
            _context = context;
        }

        // 1. GET: List of All Rates
        public async Task<IActionResult> Index()
        {
            var rates = _context.FreightRates
                .Include(f => f.Customer)
                .Include(f => f.Route);
            return View(await rates.ToListAsync());
        }

        // 2. GET: Create New Rate (Form)
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName");

            // Route dikhate waqt "Ahmedabad -> Surat" format me dikhayein
            var routes = _context.Routes.Select(r => new {
                r.RouteId,
                RouteName = r.FromCity + " -> " + r.ToCity + " (" + r.DistanceKm + " km)"
            }).ToList();

            ViewData["RouteId"] = new SelectList(routes, "RouteId", "RouteName");
            return View();
        }

        // 3. POST: Save Data
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FreightRate freightRate)
        {
            // Validation hatao taaki form aasani se submit ho
            ModelState.Remove("Customer");
            ModelState.Remove("Route");

            if (ModelState.IsValid)
            {
                // Check karo ki is Customer+Route ke liye pehle se rate to nahi hai?
                bool exists = await _context.FreightRates.AnyAsync(r =>
                    r.CustomerId == freightRate.CustomerId &&
                    r.RouteId == freightRate.RouteId);

                if (exists)
                {
                    ModelState.AddModelError("", "Rate for this Route & Customer already exists!");
                }
                else
                {
                    _context.Add(freightRate);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            // Error aaya to Dropdown wapis bharna padega
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName", freightRate.CustomerId);

            var routes = _context.Routes.Select(r => new {
                r.RouteId,
                RouteName = r.FromCity + " -> " + r.ToCity
            }).ToList();
            ViewData["RouteId"] = new SelectList(routes, "RouteId", "RouteName", freightRate.RouteId);

            return View(freightRate);
        }

        // 4. Delete Rate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var rate = await _context.FreightRates.FindAsync(id);
            if (rate != null)
            {
                _context.FreightRates.Remove(rate);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}