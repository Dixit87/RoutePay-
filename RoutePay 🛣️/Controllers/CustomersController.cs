using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class CustomersController : Controller
    {
        private readonly RoutePayDbContext _context;

        public CustomersController(RoutePayDbContext context)
        {
            _context = context;
        }

        // =========================
        // MAIN LIST (PAGE LOAD)
        // =========================
        public async Task<IActionResult> Index()
        {
            int pageSize = 2;
            int page = 1;

            var query = _context.Customers.AsQueryable();

            int totalRecords = await query.CountAsync();

            var customers = await query
                .OrderByDescending(x => x.CustomerId)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = page;

            return View(customers);
        }

        // =========================
        // AJAX SEARCH + FILTER + PAGINATION
        // =========================
        public async Task<IActionResult> Search(string search, bool? status, int page = 1)
        {
            int pageSize = 2;

            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(x =>
                    x.CustomerName.Contains(search) ||
                    x.Phone.Contains(search) ||
                    x.Email.Contains(search));
            }

            if (status.HasValue)
            {
                query = query.Where(x => x.IsActive == status.Value);
            }

            int totalRecords = await query.CountAsync();

            var customers = await query
                .OrderByDescending(x => x.CustomerId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            ViewBag.CurrentPage = page;

            return PartialView("_CustomerTable", customers);
        }

        // =========================
        // CREATE
        // =========================
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Customer model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Customers.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // DETAILS
        // =========================
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // =========================
        // EDIT
        // =========================
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Customer model)
        {
            if (!ModelState.IsValid)
                return View(model);

            _context.Customers.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // SOFT DELETE
        // =========================
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null) return NotFound();

            customer.IsActive = false;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // AJAX STATUS TOGGLE
        // =========================
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return Json(new { success = false });

            customer.IsActive = !customer.IsActive;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
    }
}
