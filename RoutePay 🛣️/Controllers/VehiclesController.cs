using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class VehiclesController : Controller
    {
        private readonly RoutePayDbContext _context;
        public VehiclesController(RoutePayDbContext context) => _context = context;

        // PAGE LOAD
        public async Task<IActionResult> Index()
        {
            int pageSize = 3;
            int page = 1;

            var total = await _context.Vehicles.CountAsync();
            var data = await _context.Vehicles
                .OrderByDescending(x => x.VehicleId)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = page;

            return View(data);
        }

        // AJAX SEARCH + FILTER + PAGINATION
        public async Task<IActionResult> Search(string search, bool? status, int page = 1)
        {
            int pageSize = 3;
            var q = _context.Vehicles.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(x =>
                    x.VehicleNumber.Contains(search) ||
                    x.VehicleType.Contains(search));
            }

            if (status.HasValue)
                q = q.Where(x => x.IsActive == status.Value);

            int total = await q.CountAsync();

            var data = await q.OrderByDescending(x => x.VehicleId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = page;

            return PartialView("_VehicleTable", data);
        }

        // CREATE
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Vehicle model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Vehicles.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var v = await _context.Vehicles.FindAsync(id);
            if (v == null) return NotFound();
            return View(v);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Vehicle model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Vehicles.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        public async Task<IActionResult> Details(int id)
        {
            var v = await _context.Vehicles.FindAsync(id);
            if (v == null) return NotFound();
            return View(v);
        }

        // SOFT DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var v = await _context.Vehicles.FindAsync(id);
            if (v == null) return NotFound();
            v.IsActive = false;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // AJAX TOGGLE
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var v = await _context.Vehicles.FindAsync(id);
            if (v == null) return Json(new { success = false });
            v.IsActive = !v.IsActive;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
    }
}
