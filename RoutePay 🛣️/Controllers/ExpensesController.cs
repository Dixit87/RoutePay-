using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class ExpensesController : Controller
    {
        private readonly RoutePayDbContext _context;

        public ExpensesController(RoutePayDbContext context)
        {
            _context = context;
        }

        // 1. GET: Expenses List (History)
        // GET: Expenses with Filters
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate, int? vehicleId)
        {
            // 1. Query shuru karo
            var query = _context.Expenses
                .Include(e => e.Vehicle)
                .AsQueryable();

            // 2. Date Filter lagao
            if (fromDate.HasValue)
            {
                query = query.Where(e => e.ExpenseDate >= fromDate.Value);
            }
            if (toDate.HasValue)
            {
                query = query.Where(e => e.ExpenseDate <= toDate.Value);
            }

            // 3. Vehicle Filter lagao
            if (vehicleId.HasValue)
            {
                query = query.Where(e => e.VehicleId == vehicleId);
            }

            // 4. Data fetch karo
            var expenses = await query
                .OrderByDescending(e => e.ExpenseDate)
                .ToListAsync();

            // 5. Dropdown ke liye Vehicles load karo
            var vehicles = _context.Vehicles
                .Select(v => new { v.VehicleId, DisplayText = v.VehicleNumber + " (" + v.VehicleType + ")" })
                .ToList();

            ViewData["VehicleList"] = new SelectList(vehicles, "VehicleId", "DisplayText", vehicleId);
            ViewData["FromDate"] = fromDate?.ToString("yyyy-MM-dd");
            ViewData["ToDate"] = toDate?.ToString("yyyy-MM-dd");

            return View(expenses);
        }

        // 2. GET: Add Expense Form
        public IActionResult Create()
        {
            // Dropdown ke liye Gadiyon ki list bhejo
            // Format: "RJ-04-MM-1234 (Truck)"
            var vehicles = _context.Vehicles
                .Select(v => new {
                    v.VehicleId,
                    DisplayText = v.VehicleNumber + " (" + v.VehicleType + ")"
                }).ToList();

            ViewData["VehicleId"] = new SelectList(vehicles, "VehicleId", "DisplayText");
            return View();
        }

        // 3. POST: Save Expense
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Expense expense)
        {
            if (ModelState.IsValid)
            {
                _context.Expenses.Add(expense);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Agar error aaye to dropdown wapis bharo
            var vehicles = _context.Vehicles
                .Select(v => new {
                    v.VehicleId,
                    DisplayText = v.VehicleNumber + " (" + v.VehicleType + ")"
                }).ToList();
            ViewData["VehicleId"] = new SelectList(vehicles, "VehicleId", "DisplayText", expense.VehicleId);

            return View(expense);
        }

        // 4. DELETE Logic (Agar galti se add ho jaye)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // 1. GET: Edit Page (Purana data dikhao)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var expense = await _context.Expenses.FindAsync(id);
            if (expense == null) return NotFound();

            // Dropdown ke liye Gadiyon ki list wapis bhejo
            var vehicles = _context.Vehicles
                .Select(v => new {
                    v.VehicleId,
                    DisplayText = v.VehicleNumber + " (" + v.VehicleType + ")"
                }).ToList();

            // "expense.VehicleId" pass kiya hai taaki purani gadi select hokar aaye
            ViewData["VehicleId"] = new SelectList(vehicles, "VehicleId", "DisplayText", expense.VehicleId);

            return View(expense);
        }

        // 2. POST: Update Logic
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Expense expense)
        {
            if (id != expense.ExpenseId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(expense);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Expenses.Any(e => e.ExpenseId == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // Error aaye to dropdown wapis bharo
            var vehicles = _context.Vehicles
                .Select(v => new { v.VehicleId, DisplayText = v.VehicleNumber + " (" + v.VehicleType + ")" })
                .ToList();
            ViewData["VehicleId"] = new SelectList(vehicles, "VehicleId", "DisplayText", expense.VehicleId);

            return View(expense);
        }
    }
}