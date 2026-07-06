using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class PaymentsController : Controller
    {
        private readonly RoutePayDbContext _context;

        public PaymentsController(RoutePayDbContext context)
        {
            _context = context;
        }
        // GET: Payments History (Sabhi Payments ki list)
        public async Task<IActionResult> Index()
        {
            var payments = await _context.Payments
                .Include(p => p.Invoice)
                .ThenInclude(i => i.Consignment)
                .ThenInclude(c => c.Customer) // Customer ka naam dikhane ke liye
                .OrderByDescending(p => p.PaymentDate) // Latest payment sabse upar
                .ToListAsync();

            return View(payments);
        }

        // GET: Payment Entry Form
        public async Task<IActionResult> Create(int invoiceId)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Consignment).ThenInclude(c => c.Customer)
                .FirstOrDefaultAsync(i => i.InvoiceId == invoiceId);

            if (invoice == null) return NotFound();

            // Calculate Pending Amount
            var pendingAmount = invoice.TotalAmount - invoice.ReceivedAmount;

            // Agar paisa pura aa chuka hai, to wapis bhej do
            if (pendingAmount <= 0)
            {
                TempData["Error"] = "This invoice is already fully paid!";
                return RedirectToAction("Details", "Invoices", new { id = invoiceId });
            }

            // View ko data bhejo
            ViewBag.InvoiceNo = invoice.InvoiceNo;
            ViewBag.CustomerName = invoice.Consignment?.Customer?.CustomerName;
            ViewBag.TotalAmount = invoice.TotalAmount;
            ViewBag.Received = invoice.ReceivedAmount;
            ViewBag.Pending = pendingAmount;

            // Model initialize karo (Default amount = pending amount)
            var payment = new Payment
            {
                InvoiceId = invoiceId,
                Amount = pendingAmount, // By default pura baki paisa dikhao
                PaymentDate = DateTime.Now
            };

            return View(payment);
        }

        // POST: Save Payment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            // 1. Invoice nikalo
            var invoice = await _context.Invoices.FindAsync(payment.InvoiceId);
            if (invoice == null) return NotFound();

            // 2. Validation: Kya user pending se zyada paisa daal raha hai?
            var pendingAmount = invoice.TotalAmount - invoice.ReceivedAmount;

            if (payment.Amount > pendingAmount)
            {
                ModelState.AddModelError("Amount", $"Amount cannot be greater than Pending Amount (₹{pendingAmount})");
            }

            if (ModelState.IsValid)
            {
                // 3. Payment Save Karo
                _context.Payments.Add(payment);

                // 4. Invoice Update Karo (Received Amount Badhao)
                invoice.ReceivedAmount += payment.Amount;

                // 5. Status Update Logic
                // Note: Hum thoda margin (0.99) rakhte hain rounding error ke liye
                if (invoice.ReceivedAmount >= (invoice.TotalAmount - 0.99m))
                {
                    invoice.Status = "Paid";
                }
                else
                {
                    invoice.Status = "Partial";
                }

                _context.Invoices.Update(invoice);
                await _context.SaveChangesAsync();

                return RedirectToAction("Details", "Invoices", new { id = payment.InvoiceId });
            }

            // Agar Error hai to wapis View dikhao
            ViewBag.InvoiceNo = invoice.InvoiceNo;
            ViewBag.CustomerName = "Customer"; // Reload logic needed here ideally
            ViewBag.Pending = pendingAmount;

            return View(payment);
        }

        // 1. GET: Delete Confirmation Page
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var payment = await _context.Payments
                .Include(p => p.Invoice) // Invoice details chahiye hongi
                .FirstOrDefaultAsync(m => m.PaymentId == id);

            if (payment == null) return NotFound();

            return View(payment);
        }

        // 2. POST: Asli Delete Logic (Revert Calculation)
        // DELETE: Sirf Admin payment uda sakta hai
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment != null)
            {
                // STEP A: Invoice dhundo jiska ye paisa tha
                var invoice = await _context.Invoices.FindAsync(payment.InvoiceId);

                if (invoice != null)
                {
                    // STEP B: Invoice me se paisa wapis kam karo
                    invoice.ReceivedAmount -= payment.Amount;

                    // STEP C: Status wapis check karo
                    // Agar paisa kam ho gaya, to status 'Paid' se hatana padega
                    if (invoice.ReceivedAmount < invoice.TotalAmount)
                    {
                        // Agar 0 bacha hai to 'Generated' (Unpaid), nahi to 'Partial'
                        invoice.Status = invoice.ReceivedAmount <= 0 ? "Generated" : "Partial";
                    }

                    _context.Invoices.Update(invoice);
                }

                // STEP D: Payment uda do
                _context.Payments.Remove(payment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}   