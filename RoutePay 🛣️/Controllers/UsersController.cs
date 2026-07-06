using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RoutePay.Models.ViewModels;

namespace RoutePay.Controllers
{
    [Authorize(Roles = "Admin")] // Sirf Admin hi ye page khol sakta hai 🔒
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // 1. GET: Users List
        // UPDATED INDEX METHOD
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<EditUserViewModel>(); // Hum EditViewModel reuse kar rahe hain list ke liye

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new EditUserViewModel
                {
                    Id = user.Id, // 🔥 ID ZAROORI HAI Buttons ke liye
                    Email = user.Email,
                    SelectedRole = string.Join(", ", roles)
                });
            }

            return View(userList);
        }

        // 2. GET: Create User Page
        public IActionResult Create()
        {
            // Dropdown ke liye Roles bhejo (Admin, Manager, Staff)
            ViewBag.Roles = new SelectList(_roleManager.Roles.Select(r => r.Name).ToList());
            return View();
        }

        // 3. POST: Create User Logic
        [HttpPost]
        public async Task<IActionResult> Create(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // User ban gaya, ab Role assign karo
                    await _userManager.AddToRoleAsync(user, model.SelectedRole);
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            // Error aaya to Dropdown wapis bharo
            ViewBag.Roles = new SelectList(_roleManager.Roles.Select(r => r.Name).ToList());
            return View(model);
        }

        // --- 1. GET: Edit Page (User ka purana role load karo) ---
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // User ke current roles nikalo
            var userRoles = await _userManager.GetRolesAsync(user);

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                SelectedRole = userRoles.FirstOrDefault() // Pehla role select karo
            };

            // Dropdown bharo
            ViewBag.Roles = new SelectList(_roleManager.Roles.Select(r => r.Name).ToList());
            return View(model);
        }

        // --- 2. POST: Edit Logic (Role update karo) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Purane roles hatao
            var userRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, userRoles);

            // Naya role add karo
            await _userManager.AddToRoleAsync(user, model.SelectedRole);

            return RedirectToAction(nameof(Index));
        }

        // --- 3. POST: Delete User ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
            {
                // Safety: Khud ko delete mat karne do (Admin lockout na ho jaye)
                if (User.Identity.Name == user.UserName)
                {
                    TempData["Error"] = "You cannot delete your own account!";
                    return RedirectToAction(nameof(Index));
                }

                await _userManager.DeleteAsync(user);
            }
            return RedirectToAction(nameof(Index));
        }

        // --- 4. GET: Change Password Page ---
        public async Task<IActionResult> ChangePassword(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var model = new ResetPasswordViewModel
            {
                Id = user.Id,
                Email = user.Email
            };

            return View(model);
        }

        // --- 5. POST: Change Password Logic ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            // Step 1: Password Reset Token generate karo
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Step 2: Naya password set karo
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (result.Succeeded)
            {
                TempData["Success"] = "Password changed successfully!";
                return RedirectToAction(nameof(Index));
            }

            // Agar koi error aaye (jaise password weak hai)
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(model);
        }
    }
}