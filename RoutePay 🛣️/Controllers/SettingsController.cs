using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;
using RoutePay.Models;

namespace RoutePay.Controllers
{
    [Authorize(Roles = "Admin")] // Sirf Admin settings change kar sakta hai
    public class SettingsController : Controller
    {
        private readonly RoutePayDbContext _context;
        private readonly IWebHostEnvironment _env; // File Upload ke liye

        public SettingsController(RoutePayDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Settings Page
        public async Task<IActionResult> Index()
        {
            // Hamesha pehla record nikalo
            var settings = await _context.CompanySettings.FirstOrDefaultAsync();

            // Agar database khali hai, to naya (empty) object bhejo
            if (settings == null)
            {
                settings = new CompanySettings();
            }

            return View(settings);
        }

        // POST: Save Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CompanySettings model, IFormFile? logoFile)
        {
            // 1. Database se purana data nikalo (agar hai to)
            var existingSettings = await _context.CompanySettings.FirstOrDefaultAsync();

            // 2. LOGO UPLOAD LOGIC 📸
            if (logoFile != null)
            {
                // Uploads folder ka path
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                // Unique file name (logo_guid.png)
                string uniqueFileName = "logo_" + Guid.NewGuid().ToString() + "_" + logoFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // File save karo
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await logoFile.CopyToAsync(fileStream);
                }

                // Model mein path set karo
                model.LogoPath = uniqueFileName;
            }
            else
            {
                // Agar nayi file nahi aayi, to purana logo hi rakho
                if (existingSettings != null)
                {
                    model.LogoPath = existingSettings.LogoPath;
                }
            }

            // 3. DATABASE SAVE LOGIC
            if (existingSettings == null)
            {
                // Pehli baar save ho raha hai -> ADD
                _context.CompanySettings.Add(model);
            }
            else
            {
                // Pehle se hai -> UPDATE
                existingSettings.CompanyName = model.CompanyName;
                existingSettings.Address = model.Address;
                existingSettings.Phone = model.Phone;
                existingSettings.Email = model.Email;
                existingSettings.GSTNo = model.GSTNo;
                existingSettings.InvoicePrefix = model.InvoicePrefix;
                existingSettings.CurrentInvoiceNo = model.CurrentInvoiceNo;
                existingSettings.LogoPath = model.LogoPath; // Updated logo

                _context.CompanySettings.Update(existingSettings);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Settings saved successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}