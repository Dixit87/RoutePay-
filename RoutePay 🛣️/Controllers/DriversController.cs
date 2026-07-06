using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class DriversController : Controller
    {
        private readonly RoutePayDbContext _context;
        public DriversController(RoutePayDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            int pageSize = 5;
            var total = await _context.Drivers.CountAsync();

            var data = await _context.Drivers
                .OrderByDescending(x => x.DriverId)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = 1;

            return View(data);
        }

        public async Task<IActionResult> Search(string search, bool? status, int page = 1)
        {
            int pageSize = 5;
            var q = _context.Drivers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(x =>
                    x.DriverName.Contains(search) ||
                    x.Phone.Contains(search) ||
                    x.LicenseNumber.Contains(search));
            }

            if (status.HasValue)
                q = q.Where(x => x.IsActive == status.Value);

            int total = await q.CountAsync();

            var data = await q
                .OrderByDescending(x => x.DriverId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = page;

            return PartialView("_DriverTable", data);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Driver model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Drivers.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var d = await _context.Drivers.FindAsync(id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Driver model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Drivers.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var d = await _context.Drivers.FindAsync(id);
            if (d == null) return NotFound();
            return View(d);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var d = await _context.Drivers.FindAsync(id);
            if (d == null) return Json(new { success = false });

            d.IsActive = !d.IsActive;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
