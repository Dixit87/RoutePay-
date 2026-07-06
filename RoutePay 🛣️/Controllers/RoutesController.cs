using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class RoutesController : Controller
    {
        private readonly RoutePayDbContext _context;
        public RoutesController(RoutePayDbContext context) => _context = context;

        // PAGE LOAD
        public async Task<IActionResult> Index()
        {
            int pageSize = 5;
            var total = await _context.Routes.CountAsync();

            var data = await _context.Routes
                .OrderByDescending(x => x.RouteId)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = 1;

            return View(data);
        }

        // AJAX SEARCH + FILTER + PAGINATION
        public async Task<IActionResult> Search(string search, bool? status, int page = 1)
        {
            int pageSize = 5;
            var q = _context.Routes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(x =>
                    x.FromCity.Contains(search) ||
                    x.ToCity.Contains(search));
            }

            if (status.HasValue)
                q = q.Where(x => x.IsActive == status.Value);

            int total = await q.CountAsync();

            var data = await q.OrderByDescending(x => x.RouteId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = page;

            return PartialView("_RouteTable", data);
        }

        // CREATE
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(TransportRoute model)

        {
            if (!ModelState.IsValid) return View(model);
            _context.Routes.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var r = await _context.Routes.FindAsync(id);
            if (r == null) return NotFound();
            return View(r);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(TransportRoute model)

        {
            if (!ModelState.IsValid) return View(model);
            _context.Routes.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var r = await _context.Routes.FindAsync(id);
            if (r == null) return NotFound();
            return View(r);
        }

        // AJAX TOGGLE
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var r = await _context.Routes.FindAsync(id);
            if (r == null) return Json(new { success = false });

            r.IsActive = !r.IsActive;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
