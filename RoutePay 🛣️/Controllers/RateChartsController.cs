using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace RoutePay.Controllers
{
    public class RateChartController : Controller
    {
        private readonly RoutePayDbContext _context;
        public RateChartController(RoutePayDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            int pageSize = 5;
            var total = await _context.RateCharts.CountAsync();

            var data = await _context.RateCharts
                .Include(x => x.Route)
                 .Include(x => x.Vehicle)
                .OrderByDescending(x => x.RateChartId)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = 1;

            return View(data);
        }

        public async Task<IActionResult> Search(string search, int? routeId, bool? status, int page = 1)
        {
            int pageSize = 5;
            var q = _context.RateCharts
      .Include(x => x.Route)
      .Include(x => x.Vehicle)
      .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                q = q.Where(x =>
                    x.Route.FromCity.Contains(search) ||
                    x.Route.ToCity.Contains(search) ||
                    x.Vehicle.VehicleType.Contains(search)
                );
            }

            if (routeId.HasValue)
                q = q.Where(x => x.RouteId == routeId.Value);

            if (status.HasValue)
                q = q.Where(x => x.IsActive == status.Value);

            int total = await q.CountAsync();

            var data = await q
                .OrderByDescending(x => x.RateChartId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);
            ViewBag.CurrentPage = page;

            return PartialView("_RateChartTable", data);
        }

        public IActionResult Create()
        {
            ViewBag.Routes = new SelectList(
                _context.Routes
                    .Where(r => r.IsActive)
                    .Select(r => new
                    {
                        r.RouteId,
                        RouteName = r.FromCity + " → " + r.ToCity
                    }),
                "RouteId",
                "RouteName"
            );

            ViewBag.Vehicles = new SelectList(
                _context.Vehicles.Where(v => v.IsActive),
                "VehicleId",
                "VehicleType"
            );

            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Create(RateChart model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Routes = new SelectList(
                    _context.Routes
                        .Where(r => r.IsActive)
                        .Select(r => new {
                            r.RouteId,
                            RouteName = r.FromCity + " → " + r.ToCity
                        }),
                    "RouteId",
                    "RouteName",
                    model.RouteId
                );

                ViewBag.Vehicles = new SelectList(
                    _context.Vehicles.Where(v => v.IsActive),
                    "VehicleId",
                    "VehicleType",
                    model.VehicleId
                );

                return View(model);
            }

            _context.RateCharts.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.RateCharts
                .Include(x => x.Route)
                .Include(x => x.Vehicle)
                .FirstOrDefaultAsync(x => x.RateChartId == id);

            if (item == null) return NotFound();
            return View(item);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.RateCharts.FindAsync(id);
            if (item == null) return NotFound();

            BindDropdowns(item.RouteId, item.VehicleId);
            return View(item);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(RateChart model)
        {
            if (!ModelState.IsValid)
            {
                BindDropdowns();
                return View(model);
            }

            _context.RateCharts.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var r = await _context.RateCharts.FindAsync(id);
            if (r == null) return Json(new { success = false });

            r.IsActive = !r.IsActive;
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        private void BindDropdowns(int? routeId = null, int? vehicleId = null)
        {
            ViewBag.Routes = new SelectList(
                _context.Routes.Where(x => x.IsActive)
                    .Select(r => new
                    {
                        r.RouteId,
                        Name = r.FromCity + " → " + r.ToCity
                    }),
                "RouteId",
                "Name",
                routeId
            );

            ViewBag.Vehicles = new SelectList(
                _context.Vehicles.Where(x => x.IsActive),
                "VehicleId",      // VALUE
                "VehicleType",    // TEXT (Truck, Tempo, etc.)
                vehicleId
            );
        }


    }
}
