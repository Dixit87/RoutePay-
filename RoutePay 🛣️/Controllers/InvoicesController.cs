using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    public class InvoicesController : Controller
    {
        private readonly RoutePayDbContext _context;

        public InvoicesController(RoutePayDbContext context)
        {
            _context = context;
        }

        // GET: Invoices (History)
        // GET: Invoices (History with Search)
        public async Task<IActionResult> Index(string searchString)
        {
            var query = _context.Invoices
                .Include(i => i.Consignment)
                .ThenInclude(c => c.Customer)
                .AsQueryable();

            // Agar user ne kuch search kiya hai
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(i =>
                    i.InvoiceNo.Contains(searchString) ||
                    (i.Consignment.Customer.CustomerName != null && i.Consignment.Customer.CustomerName.Contains(searchString))
                );
            }

            var invoices = await query
                .OrderByDescending(i => i.InvoiceDate)
                .ToListAsync();

            // Search box mein value wapis dikhane ke liye
            ViewData["CurrentFilter"] = searchString;

            return View(invoices);
        }

        // CREATE (GET)
        public IActionResult Create(int consignmentId)
        {
            var consignment = _context.Consignments
                .Include(x => x.Customer)
                .Include(x => x.Route)
                .Include(x => x.Vehicle)
                .FirstOrDefault(x => x.ConsignmentId == consignmentId);

            if (consignment == null)
                return NotFound();

            ViewBag.Consignment = consignment;
            return View(consignment);
        }

        [HttpPost]
        [Route("Invoices/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int ConsignmentId, decimal GSTPercent)
        {
            // 1. Consignment Dhundo
            var consignment = await _context.Consignments
                .FirstOrDefaultAsync(x => x.ConsignmentId == ConsignmentId);

            if (consignment == null) return NotFound("Consignment not found");

            // 2. Calculation
            var gstAmount = Math.Round(consignment.FreightAmount * GSTPercent / 100, 2);
            var totalAmount = consignment.FreightAmount + gstAmount;

            // 3. Naya Invoice Banao
            var invoice = new Invoice
            {
                ConsignmentId = ConsignmentId,
                InvoiceNo = $"INV-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}",
                InvoiceDate = DateTime.Now,
                SubTotal = consignment.FreightAmount,
                GSTPercent = GSTPercent,
                GSTAmount = gstAmount,
                TotalAmount = totalAmount,
                Status = "Generated"
            };

            try
            {
                // 4. Invoice Save Karo
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync(); // Yahan InvoiceId generate ho jayega

                // 5. CRITICAL: Consignment ko batao ki uska Bill ban gaya (Link Update)
                consignment.InvoiceId = invoice.InvoiceId;
                _context.Consignments.Update(consignment);
                await _context.SaveChangesAsync();

                // 6. Redirect to Details
                return RedirectToAction("Details", new { id = invoice.InvoiceId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error saving invoice.");
                return View(consignment); // Error aaye to wapis form dikhao
            }
        }

        // GET: Invoices/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Consignment)                // 1. Consignment load karo
                    .ThenInclude(c => c.Customer)           // 2. Uske andar Customer load karo
                .Include(i => i.Consignment)
                    .ThenInclude(c => c.Route)              // 3. Route load karo
                .Include(i => i.Consignment)
                    .ThenInclude(c => c.Vehicle)            // 4. Vehicle load karo
                .FirstOrDefaultAsync(m => m.InvoiceId == id);

            if (invoice == null)
            {
                return NotFound();
            }

            // Safety Check: Agar Invoice hai par Consignment data gayab hai
            if (invoice.Consignment == null)
            {
                return NotFound("Invoice found, but linked Consignment data is missing!");
            }

            return View(invoice);
        }

        // GET: Invoices/Pending
        // Wo consignments dikhao jo deliver ho gaye par bill nahi bana
        public async Task<IActionResult> Pending()
        {
            var pendingConsignments = await _context.Consignments
                .Include(c => c.Customer)
                .Include(c => c.Route)
                .Include(c => c.Vehicle)
                // Logic: Jiska InvoiceId null ho
                .Where(c => c.InvoiceId == null)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();

            return View(pendingConsignments);
        }

        // POST: Mark Invoice as Paid
        [HttpPost]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice != null)
            {
                invoice.Status = "Paid";
                await _context.SaveChangesAsync();
            }
            // Wapis Details page par bhej do
            return RedirectToAction("Details", new { id = id });
        }
        // 1. GET: Delete Confirmation Page
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var invoice = await _context.Invoices
                .Include(i => i.Consignment)
                .Include(i => i.Consignment.Customer) // Customer naam dikhane ke liye
                .FirstOrDefaultAsync(m => m.InvoiceId == id);

            if (invoice == null) return NotFound();

            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Invoice aur Consignment dono load karein
            var invoice = await _context.Invoices
                .Include(i => i.Consignment)
                .FirstOrDefaultAsync(i => i.InvoiceId == id);

            if (invoice != null)
            {
                // ---------------------------------------------------------
                // 🕵️‍♂️ AUDIT LOG ENTRY (Ye Naya Code Hai)
                // ---------------------------------------------------------
                var log = new AuditLog
                {
                    UserName = User.Identity.Name ?? "Unknown", // Admin ka email
                    Action = "DELETE",
                    Module = "Invoice",
                    // Description mein likh rahe hain ki kaunsa bill aur kitne ka tha
                    Description = $"Deleted Invoice #{invoice.InvoiceId} (Amount: ₹{invoice.TotalAmount}) for Consignment #{invoice.ConsignmentId}",
                    Timestamp = DateTime.Now
                };
                _context.AuditLogs.Add(log);
                // ---------------------------------------------------------

                // STEP A: Consignment ko Free karo (Aapka Sahi Logic)
                if (invoice.Consignment != null)
                {
                    invoice.Consignment.InvoiceId = null; // Link todd diya
                    _context.Consignments.Update(invoice.Consignment);
                }

                // STEP B: Invoice delete karo
                _context.Invoices.Remove(invoice);

                // STEP C: Save (Log + Delete + Update sab ek sath save hoga)
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        // 1. GET: Edit Page dikhao
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var invoice = await _context.Invoices
                .Include(i => i.Consignment)
                .ThenInclude(c => c.Customer) // Customer ka naam dikhane ke liye
                .FirstOrDefaultAsync(i => i.InvoiceId == id);

            if (invoice == null) return NotFound();

            return View(invoice);
        }

        // 2. POST: Edit Save Karo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Invoice model)
        {
            if (id != model.InvoiceId) return NotFound();

            // Database se asli record nikalo
            var invoiceToUpdate = await _context.Invoices.FindAsync(id);

            if (invoiceToUpdate == null) return NotFound();

            try
            {
                // --- DATA UPDATE KARO ---
                invoiceToUpdate.InvoiceNo = model.InvoiceNo;
                invoiceToUpdate.InvoiceDate = model.InvoiceDate;
                invoiceToUpdate.Status = model.Status; // Paid/Unpaid user change kar sake
                invoiceToUpdate.GSTPercent = model.GSTPercent;

                // --- RE-CALCULATION (Agar GST change hua to amount badalna padega) ---
                // SubTotal wahi rahega jo Consignment ka tha
                var newGstAmount = Math.Round(invoiceToUpdate.SubTotal * model.GSTPercent / 100, 2);
                invoiceToUpdate.GSTAmount = newGstAmount;
                invoiceToUpdate.TotalAmount = invoiceToUpdate.SubTotal + newGstAmount;

                _context.Invoices.Update(invoiceToUpdate);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Invoices.Any(e => e.InvoiceId == id)) return NotFound();
                else throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Invoices/Print/5
        public async Task<IActionResult> Print(int id)
        {
            // 1. Invoice ka Data nikalo (Relations ke sath)
            var invoice = await _context.Invoices
                .Include(i => i.Consignment)
                .ThenInclude(c => c.Customer)
                .Include(i => i.Consignment.Route)
                .Include(i => i.Consignment.Vehicle)
                .FirstOrDefaultAsync(m => m.InvoiceId == id);

            if (invoice == null) return NotFound();

            // 2. Company Settings nikalo
            var company = await _context.CompanySettings.FirstOrDefaultAsync();

            // Agar settings nahi bhari, to empty object bana lo taaki error na aaye
            if (company == null) company = new CompanySettings();

            // 3. ViewModel mein daal kar View ko bhejo
            var model = new RoutePay.Models.ViewModels.InvoicePrintViewModel
            {
                Invoice = invoice,
                Company = company
            };

            return View(model);
        }
    }
}
