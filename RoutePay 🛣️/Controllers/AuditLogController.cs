using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    [Authorize(Roles = "Admin")] // Sirf Admin dekh sakta hai
    public class AuditLogController : Controller
    {
        private readonly RoutePayDbContext _context;

        public AuditLogController(RoutePayDbContext context)
        {
            _context = context;
        }

        // GET: Audit Logs List
        public async Task<IActionResult> Index()
        {
            // Latest logs upar dikhao (Descending Order)
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(100) // Sirf last 100 logs dikhao (Performance ke liye)
                .ToListAsync();

            return View(logs);
        }

        // --- HELPER METHOD: Dusre Controllers se call karne ke liye ---
        // Isse hum static method nahi bana rahe taaki Context use kar sakein.
        // Hum manually entry karenge jahan zaroorat hogi.
    }
}