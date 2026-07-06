using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class TripsController : Controller
    {
        private readonly RoutePayDbContext _context;

        public TripsController(RoutePayDbContext context)
        {
            _context = context;
        }

       
        public async Task<IActionResult> Index()
        {
            var trips = _context.Trips
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .OrderByDescending(t => t.StartDate);
            return View(await trips.ToListAsync());
        }

        
        public IActionResult Create()
        {
            
            ViewData["DriverId"] = new SelectList(_context.Drivers.Where(d => d.IsActive), "DriverId", "DriverName");
            ViewData["VehicleId"] = new SelectList(_context.Vehicles, "VehicleId", "VehicleNumber"); 
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Trip trip)
        {
           
            trip.TripNo = $"TRP-{DateTime.Now:yyyyMMdd}-{new Random().Next(100, 999)}";
            trip.Status = "In-Transit"; 

          
            try
            {
                _context.Add(trip);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error saving trip: " + ex.Message);
            }

           
            ViewData["DriverId"] = new SelectList(_context.Drivers.Where(d => d.IsActive), "DriverId", "DriverName", trip.DriverId);
            ViewData["VehicleId"] = new SelectList(_context.Vehicles, "VehicleId", "VehicleNumber", trip.VehicleId);
            return View(trip);
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var trip = await _context.Trips
                .Include(t => t.Vehicle)
                .Include(t => t.Driver)
               
                .Include(t => t.Consignments)
                    .ThenInclude(c => c.Customer)
                .Include(t => t.Consignments)
                    .ThenInclude(c => c.Route)
               
                .Include(t => t.TripExpenses)
                .FirstOrDefaultAsync(m => m.TripId == id);

            if (trip == null) return NotFound();

          
            var pendingConsignments = _context.Consignments
                .Where(c => c.TripId == null && c.IsActive)
                .Include(c => c.Route)
                .Include(c => c.Customer)
                .Select(c => new {
                    c.ConsignmentId,
                    DisplayText = $"#CN-{c.ConsignmentId:D4} : {c.Route.ToCity} ({c.Customer.CustomerName})"
                })
                .ToList();

            ViewBag.UnassignedList = new SelectList(pendingConsignments, "ConsignmentId", "DisplayText");

            return View(trip);
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddConsignment(int TripId, int ConsignmentId)
        {
            var consignment = await _context.Consignments.FindAsync(ConsignmentId);
            if (consignment != null)
            {
                consignment.TripId = TripId; 
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = TripId });
        }

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveConsignment(int ConsignmentId)
        {
            var consignment = await _context.Consignments.FindAsync(ConsignmentId);
            if (consignment != null)
            {
                int tripId = consignment.TripId.Value; 
                consignment.TripId = null; 
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = tripId });
            }
            return RedirectToAction(nameof(Index));
        }


       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddExpense(TripExpense expense)
        {
            
            ModelState.Remove("Trip");

            if (ModelState.IsValid)
            {
                expense.ExpenseDate = DateTime.Now; 
                _context.TripExpenses.Add(expense);
                await _context.SaveChangesAsync();
            }
            else
            {
                
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                
            }

           
            return RedirectToAction(nameof(Details), new { id = expense.TripId });
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveExpense(int id)
        {
            var expense = await _context.TripExpenses.FindAsync(id);
            if (expense != null)
            {
                int tripId = expense.TripId;
                _context.TripExpenses.Remove(expense);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new { id = tripId });
            }
            return RedirectToAction(nameof(Index));
        }

      
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var trip = await _context.Trips.FindAsync(id);
            if (trip == null) return NotFound();

           
            ViewData["DriverId"] = new SelectList(_context.Drivers, "DriverId", "DriverName", trip.DriverId);
            ViewData["VehicleId"] = new SelectList(_context.Vehicles, "VehicleId", "VehicleNumber", trip.VehicleId);

            return View(trip);
        }

        // 7. POST: Trips/Edit/5 (Update Karna)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Trip trip)
        {
            if (id != trip.TripId) return NotFound();

           
            ModelState.Remove("Driver");
            ModelState.Remove("Vehicle");
            ModelState.Remove("Consignments");
            ModelState.Remove("TripExpenses");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trip);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Trips.Any(e => e.TripId == trip.TripId)) return NotFound();
                    else throw;
                }
                // Save hone ke baad wapis Details page par bhejo
                return RedirectToAction(nameof(Details), new { id = trip.TripId });
            }

            // Agar error aaye to Dropdown wapis bharna padega
            ViewData["DriverId"] = new SelectList(_context.Drivers, "DriverId", "DriverName", trip.DriverId);
            ViewData["VehicleId"] = new SelectList(_context.Vehicles, "VehicleId", "VehicleNumber", trip.VehicleId);
            return View(trip);
        }

        // 8. POST: Trip Close karne ke liye
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseTrip(int TripId, double EndKm, DateTime EndDate, double TotalDieselLiters)
        {
            var trip = await _context.Trips
                .Include(t => t.TripExpenses)
                .FirstOrDefaultAsync(t => t.TripId == TripId);

            if (trip == null) return NotFound();

            // 1. Validation: End KM kam nahi ho sakta
            if (EndKm <= trip.StartKm)
            {
                TempData["Error"] = "End KM cannot be less than Start KM!";
                return RedirectToAction(nameof(Details), new { id = TripId });
            }

            // 2. Data Update
            trip.EndKm = EndKm;
            trip.EndDate = EndDate;
            trip.Status = "Completed";

            // 3. Mileage Calculation (Average)
            // Formula: (Total KM) / (Total Diesel Liters)
            double totalDistance = EndKm - trip.StartKm;

            if (TotalDieselLiters > 0)
            {
                trip.Mileage = Math.Round(totalDistance / TotalDieselLiters, 2);
            }
            else
            {
                trip.Mileage = 0; // Agar diesel nahi dala to 0
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Trip Closed! Vehicle Average: {trip.Mileage} km/l";
            return RedirectToAction(nameof(Details), new { id = TripId });
        }

        // 9. POST: POD (Bilty) Upload karne ke liye
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadPOD(int TripId, int ConsignmentId, IFormFile podFile)
        {
            if (podFile != null && podFile.Length > 0)
            {
                // 1. File ka naam unique banao (taaki purani file replace na ho)
                // Example: POD_101_GUID.jpg
                var fileName = $"POD_{ConsignmentId}_{Guid.NewGuid()}{Path.GetExtension(podFile.FileName)}";

                // 2. Save karne ka path (wwwroot/uploads folder)
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                // Agar folder nahi hai to banao
                if (!Directory.Exists(uploadPath)) Directory.CreateDirectory(uploadPath);

                var filePath = Path.Combine(uploadPath, fileName);

                // 3. File ko server par copy karo
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await podFile.CopyToAsync(stream);
                }

                // 4. Database update karo
                var consignment = await _context.Consignments.FindAsync(ConsignmentId);
                if (consignment != null)
                {
                    consignment.PODImage = fileName; // Sirf naam save karenge
                    await _context.SaveChangesAsync();
                }
            }

            // Wapis Trip Dashboard par bhejo
            return RedirectToAction(nameof(Details), new { id = TripId });
        }
        // 10. GET: Trips/Print/5 (Print View)
        public async Task<IActionResult> Print(int? id)
        {
            if (id == null) return NotFound();

            var trip = await _context.Trips
                .Include(t => t.Driver)
                .Include(t => t.Vehicle)
                .Include(t => t.Consignments).ThenInclude(c => c.Customer)
                .Include(t => t.Consignments).ThenInclude(c => c.Route)
                .FirstOrDefaultAsync(m => m.TripId == id);

            if (trip == null) return NotFound();

            return View(trip);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var trip = await _context.Trips
                .Include(t => t.Vehicle)
                .Include(t => t.Driver)
                .FirstOrDefaultAsync(t => t.TripId == id);

            if (trip == null) return NotFound();

            // ❌ Completed trip delete na ho (safety)
            if (trip.Status == "Completed")
            {
                TempData["Error"] = "Completed trip cannot be deleted!";
                return RedirectToAction(nameof(Index));
            }

            return View(trip);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int TripId)
        {
            var trip = await _context.Trips
                .Include(t => t.Consignments)
                .Include(t => t.TripExpenses)
                .FirstOrDefaultAsync(t => t.TripId == TripId);

            if (trip == null)
                return NotFound();

            if (trip.Status == "Completed")
            {
                TempData["Error"] = "Completed trip cannot be deleted!";
                return RedirectToAction(nameof(Index));
            }

            // 🔥 1. FIRST delete TripExpenses (VERY IMPORTANT)
            if (trip.TripExpenses != null && trip.TripExpenses.Any())
            {
                _context.TripExpenses.RemoveRange(trip.TripExpenses);
            }

            // 🔥 2. Unassign Consignments (NOT delete)
            if (trip.Consignments != null && trip.Consignments.Any())
            {
                foreach (var c in trip.Consignments)
                {
                    c.TripId = null;   // break relation
                }
            }

            // 🔥 3. Now delete Trip
            _context.Trips.Remove(trip);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Trip deleted successfully!";

            return RedirectToAction(nameof(Index));
        }





    }
}