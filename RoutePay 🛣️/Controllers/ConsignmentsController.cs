using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class ConsignmentsController : Controller
    {
        private readonly RoutePayDbContext _context;

        public ConsignmentsController(RoutePayDbContext context)
        {
            _context = context;
        }

       
        public async Task<IActionResult> Index(string searchString, string status, int page = 1)
        {
            int pageSize = 2; 

            var query = _context.Consignments
                .Include(x => x.Customer)
                .Include(x => x.Route)
                .Include(x => x.Vehicle)
                .AsQueryable();

           
            if (!string.IsNullOrWhiteSpace(searchString))
            {
               
                searchString = searchString.Trim();

                query = query.Where(x =>
                    x.Customer.CustomerName.Contains(searchString) ||
                    x.Route.FromCity.Contains(searchString) ||
                    x.Route.ToCity.Contains(searchString) ||
                    x.Vehicle.VehicleType.Contains(searchString) ||
                    x.Vehicle.VehicleNumber.Contains(searchString) 
                );
            }

            // 2. Status Filter Logic
            if (!string.IsNullOrEmpty(status) && status != "All")
            {
                bool isActive = (status == "Active");
                query = query.Where(x => x.IsActive == isActive);
            }

            // 3. Sorting (Newest First)
            query = query.OrderByDescending(x => x.ConsignmentDate);

            // 4. Pagination Counts
            int totalRecords = await query.CountAsync();

            // 5. Fetch Data
            var data = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // 6. Pass Data to View
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = page;
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentStatus = status;

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var item = await _context.Consignments.FindAsync(id);
            if (item == null) return Json(new { success = false });

            item.IsActive = !item.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true, status = item.IsActive });
        }

        // CREATE (GET)
        public IActionResult Create()
        {
            BindDropdowns();
            return View("Create", new Consignment());
        }

        // CREATE (POST)
        [HttpPost]
        public async Task<IActionResult> Create(Consignment model)
        {
            if (!ModelState.IsValid)
            {
                BindDropdowns();
                return View("Create", model);
            }

            var rate = await _context.RateCharts
                .Where(x => x.RouteId == model.RouteId
                         && x.VehicleId == model.VehicleId
                         && x.IsActive)
                .FirstOrDefaultAsync();

            if (rate == null)
            {
                ModelState.AddModelError("", "Rate not found for selected route & vehicle.");
                BindDropdowns();
                return View("Create", model);
            }

            model.RatePerKm = rate.RatePerKm;

            var amount = model.DistanceKm * rate.RatePerKm;
            if (rate.MinFreight.HasValue && amount < rate.MinFreight.Value)
                amount = rate.MinFreight.Value;

            model.FreightAmount = amount;

            _context.Consignments.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int id)
        {
            var item = await _context.Consignments
                .Include(x => x.Customer)
                .Include(x => x.Route)
                .Include(x => x.Vehicle)
                .FirstOrDefaultAsync(x => x.ConsignmentId == id);

            if (item == null) return NotFound();

            return View(item);
        }


        // AJAX – Get Freight Rate
        [HttpGet]
        public async Task<IActionResult> GetFreight(int routeId, int vehicleId)
        {
            var rate = await _context.RateCharts
                .Where(x => x.RouteId == routeId && x.VehicleId == vehicleId && x.IsActive)
                .Select(x => new
                {
                    x.RatePerKm,
                    x.MinFreight
                })
                .FirstOrDefaultAsync();

            return Json(rate);
        }

        private void BindDropdowns(Consignment model = null)
        {
            ViewBag.Customers = new SelectList(
                _context.Customers.Where(x => x.IsActive),
                "CustomerId",
                "CustomerName",
                model?.CustomerId
            );

            ViewBag.Routes = new SelectList(
                _context.Routes.Where(x => x.IsActive)
                .Select(r => new {
                    r.RouteId,
                    RouteName = r.FromCity + " → " + r.ToCity
                }),
                "RouteId",
                "RouteName",
                model?.RouteId
            );

            ViewBag.Vehicles = new SelectList(
                _context.Vehicles.Where(x => x.IsActive),
                "VehicleId",
                "VehicleType",
                model?.VehicleId
            );
        }
        // 1. GET: Delete Page Dikhane ke liye
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var consignment = await _context.Consignments
                .Include(c => c.Customer)
                .Include(c => c.Route)
                .Include(c => c.Vehicle)
                .FirstOrDefaultAsync(m => m.ConsignmentId == id);

            if (consignment == null) return NotFound();

            return View(consignment);
        }
        // DELETE: Sirf Admin payment uda sakta hai
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var consignment = await _context.Consignments.FindAsync(id);

            if (consignment != null)
            {
                // STEP 1: Pehle is Consignment se jude saare Invoices dhundo aur delete karo
                var relatedInvoices = _context.Invoices.Where(i => i.ConsignmentId == id);
                _context.Invoices.RemoveRange(relatedInvoices);

                // STEP 2: Ab Consignment delete karo
                _context.Consignments.Remove(consignment);

                // STEP 3: Save Changes
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // --- AUTO-CALCULATION API ---

        // GET: /Consignments/GetFreightRate
        [HttpGet]
        public async Task<IActionResult> GetFreightRate(int customerId, int routeId, double weight, int boxes)
        {
            // 1. Database mein Rate dhundo
            var rateCard = await _context.FreightRates
                .FirstOrDefaultAsync(r => r.CustomerId == customerId && r.RouteId == routeId && r.IsActive);

            if (rateCard == null)
            {
                return Json(new { success = false, message = "Rate not found for this Customer & Route." });
            }

            // 2. Calculation Logic
            decimal finalAmount = 0;

            switch (rateCard.RateType)
            {
                case "PerKG":
                    finalAmount = rateCard.BaseRate * (decimal)weight;
                    break;

                case "PerBox":
                    finalAmount = rateCard.BaseRate * boxes;
                    break;

                case "PerKM":
                    // Route se distance nikalo
                    var route = await _context.Routes.FindAsync(routeId);
                    var dist = route?.DistanceKm ?? 0;
                    finalAmount = rateCard.BaseRate * dist;
                    break;

                case "Fixed":
                default:
                    finalAmount = rateCard.BaseRate;    
                    break;
            }

            // 3. Minimum Charge Check
            if (finalAmount < rateCard.MinimumCharge)
            {
                finalAmount = rateCard.MinimumCharge;
            }

            return Json(new { success = true, amount = finalAmount });
        }

        // =================== EDIT (GET) ===================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var consignment = await _context.Consignments
                .FirstOrDefaultAsync(x => x.ConsignmentId == id);

            if (consignment == null)
                return NotFound();

            BindDropdowns(consignment);

            return View(consignment); // "Edit" likhne ki zarurat nahi
        }





        // =================== EDIT (POST) ===================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Consignment consignment)
        {
            if (id != consignment.ConsignmentId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(consignment);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Consignment updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Consignments.Any(e => e.ConsignmentId == consignment.ConsignmentId))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            // ❗ Agar validation fail ho jaaye to dropdowns wapas bharna
            ViewBag.Customers = new SelectList(_context.Customers, "CustomerId", "CustomerName", consignment.CustomerId);
            ViewBag.Routes = new SelectList(_context.Routes, "RouteId", "RouteName", consignment.RouteId);
            ViewBag.Vehicles = new SelectList(_context.Vehicles, "VehicleId", "VehicleNumber", consignment.VehicleId);

            return View(consignment);
        }

    }
}
