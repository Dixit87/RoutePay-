using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models.ViewModels;

namespace RoutePay.Controllers
{
    [Authorize] // Bina login ke dashboard band 🔒
    public class HomeController : Controller
    {
        private readonly RoutePayDbContext _context;

        public HomeController(RoutePayDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();

            // 1. COMMON DATA
            model.TotalConsignments = await _context.Consignments.CountAsync();
            model.TotalVehicles = await _context.Vehicles.CountAsync();
            model.ActiveCustomers = await _context.Customers.CountAsync();

            // 2. RECENT ACTIVITY LIST (Yahan Galti Thi)
            model.RecentConsignments = await _context.Consignments
                .Include(c => c.Customer)
                .Include(c => c.Vehicle)
                .Include(c => c.Route) // 🛠️ YE LINE MISSING THI - ISKO ADD KARO
                .OrderByDescending(c => c.CreatedDate)
                .Take(5)
                .ToListAsync();

            // 3. ADMIN DATA (Profit Calculation)
            if (User.IsInRole("Admin"))
            {
                model.TotalRevenue = await _context.Invoices.SumAsync(i => (decimal?)i.TotalAmount) ?? 0;
                model.TotalExpense = await _context.Expenses.SumAsync(e => (decimal?)e.Amount) ?? 0;
                model.NetProfit = model.TotalRevenue - model.TotalExpense;
                model.PendingCollections = await _context.Invoices.SumAsync(i => (decimal?)(i.TotalAmount - i.ReceivedAmount)) ?? 0;
            }

            return View(model);
        }
    }
}