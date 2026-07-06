using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models.ViewModels; 

namespace RoutePay.Controllers
{
    public class ReportsController : Controller
    {
        private readonly RoutePayDbContext _context;

        public ReportsController(RoutePayDbContext context)
        {
            _context = context;
        }

        // GET: Financial Summary Report
        public async Task<IActionResult> Index(DateTime? fromDate, DateTime? toDate)
        {
            // 1. Default Dates (Agar user ne select nahi kiya to current month)
            var start = fromDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var end = toDate ?? DateTime.Now;

            // 2. Revenue Calculate karo (Invoices)
            var totalRevenue = await _context.Invoices
                .Where(i => i.InvoiceDate >= start && i.InvoiceDate <= end)
                .SumAsync(i => (decimal?)i.TotalAmount) ?? 0;

            // 3. Expense Calculate karo
            var totalExpense = await _context.Expenses
                .Where(e => e.ExpenseDate >= start && e.ExpenseDate <= end)
                .SumAsync(e => (decimal?)e.Amount) ?? 0;

            // 4. ViewModel Taiyar karo
            var model = new FinancialReportViewModel
            {
                FromDate = start,
                ToDate = end,
                TotalRevenue = totalRevenue,
                TotalExpense = totalExpense,
                NetProfit = totalRevenue - totalExpense
            };

            return View(model);
        }
        // GET: Dispatch / Booking Register
        public async Task<IActionResult> DispatchRegister(DateTime? fromDate, DateTime? toDate, int? customerId)
        {
            // 1. Default Dates (Agar user ne select nahi kiya to current month)
            var start = fromDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var end = toDate ?? DateTime.Now;

            // 2. Query Setup
            var query = _context.Consignments
                .Include(c => c.Customer)
                .Include(c => c.Route)
                .Include(c => c.Vehicle)
                .Where(c => c.CreatedDate >= start && c.CreatedDate <= end);

            // 3. Customer Filter (Agar select kiya hai to)
            if (customerId.HasValue)
            {
                query = query.Where(c => c.CustomerId == customerId);
            }

            // 4. Data Fetch
            var consignments = await query
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            // 5. Dropdown aur Dates wapis View par bhejo
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerName", customerId);
            ViewData["FromDate"] = start.ToString("yyyy-MM-dd");
            ViewData["ToDate"] = end.ToString("yyyy-MM-dd");

            return View(consignments);
        }

        // GET: Customer Pending Payments (Udhaari List)
        public async Task<IActionResult> PendingPayments()
        {
            // Logic:
            // 1. Invoices lo
            // 2. Customer ke hisaab se Group karo
            // 3. Totals nikalo (Billed vs Received)
            // 4. Sirf unko rakho jinka Pending > 0 hai (Optionally > 1 rupee to ignore rounding errors)

            var reportData = await _context.Invoices
                .Include(i => i.Consignment)
                .ThenInclude(c => c.Customer)
                .GroupBy(i => i.Consignment.Customer)
                .Select(g => new CustomerDueViewModel
                {
                    CustomerName = g.Key.CustomerName,
                    MobileNumber = g.Key.Phone,
                    TotalBilled = g.Sum(i => i.TotalAmount),
                    TotalReceived = g.Sum(i => i.ReceivedAmount),
                    PendingAmount = g.Sum(i => i.TotalAmount - i.ReceivedAmount)
                })
                .Where(x => x.PendingAmount > 1) // Sirf wo dikhao jinse paisa lena hai (> 1 Rs)
                .OrderByDescending(x => x.PendingAmount) // Sabse badi udhaari upar
                .ToListAsync();

            return View(reportData);
        }
        // GET: Vehicle Profitability Report
        public async Task<IActionResult> VehicleProfit(DateTime? fromDate, DateTime? toDate)
        {
            // 1. Dates set karo
            var start = fromDate ?? new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var end = toDate ?? DateTime.Now;

            // 2. Data Fetching Logic
            var reportData = await _context.Vehicles
                .Select(v => new VehicleStatsViewModel
                {
                    VehicleNumber = v.VehicleNumber,
                    VehicleType = v.VehicleType,

                    // A. Income (Consignments se Freight Amount jodo)
                    TotalIncome = _context.Consignments
                        .Where(c => c.VehicleId == v.VehicleId && c.CreatedDate >= start && c.CreatedDate <= end)
                        .Sum(c => (decimal?)c.FreightAmount) ?? 0,

                    // B. Expense (Expenses table se Amount jodo)
                    TotalExpense = _context.Expenses
                        .Where(e => e.VehicleId == v.VehicleId && e.ExpenseDate >= start && e.ExpenseDate <= end)
                        .Sum(e => (decimal?)e.Amount) ?? 0
                })
                .ToListAsync();

            // 3. Net Profit Calculate karo (Income - Expense)
            // Hum ye memory mein karte hain kyunki SQL translate mein kabhi kabhi dikkat aati hai
            foreach (var item in reportData)
            {
                item.NetProfit = item.TotalIncome - item.TotalExpense;
            }

            // Profit ke hisaab se sort karo (Sabse zyada kamane wali gadi upar)
            reportData = reportData.OrderByDescending(x => x.NetProfit).ToList();

            ViewData["FromDate"] = start.ToString("yyyy-MM-dd");
            ViewData["ToDate"] = end.ToString("yyyy-MM-dd");

            return View(reportData);
        }
    }
}