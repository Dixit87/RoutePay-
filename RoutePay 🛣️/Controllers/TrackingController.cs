using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    // Yahan [Authorize] nahi lagayenge, taaki koi bhi dekh sake
    public class TrackingController : Controller
    {
        private readonly RoutePayDbContext _context;

        public TrackingController(RoutePayDbContext context)
        {
            _context = context;
        }

        // GET: Tracking Page
        // Agar 'id' aata hai URL mein, to search karo
        public async Task<IActionResult> Index(int? id)
        {
            if (id == null)
            {
                return View(); // Khali page dikhao (Search Box wala)
            }

            // Database mein dhundo
            var consignment = await _context.Consignments
                .Include(c => c.Route)
                .Include(c => c.Vehicle)
                .Include(c => c.Customer) // Customer ka naam dikhane ke liye (optional)
                .FirstOrDefaultAsync(m => m.ConsignmentId == id);

            if (consignment == null)
            {
                ViewBag.Error = "Consignment Number not found!";
                return View();
            }

            // STATUS LOGIC: Status database mein nahi hai, to hum andaza lagayenge
            string status = "Booked"; // Default
            int progress = 25; // Progress Bar ke liye

            if (consignment.VehicleId != null)
            {
                status = "Dispatched / In Transit";
                progress = 75;
            }
            if (consignment.InvoiceId != null)
            {
                status = "Delivered & Billed";
                progress = 100;
            }

            // View ko data bhejo (ViewBag ke zariye)
            ViewBag.Status = status;
            ViewBag.Progress = progress;

            return View(consignment);
        }
    }
}