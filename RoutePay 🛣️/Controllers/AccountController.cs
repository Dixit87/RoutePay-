using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RoutePay.Models.ViewModels;

namespace RoutePay.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        // Constructor mein SignInManager inject kar rahe hain
        public AccountController(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        // 1. GET: Login Page Dikhao
        [HttpGet]
        public IActionResult Login()
        {
            // Agar pehle se login hai, to Dashboard bhejo
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // 2. POST: Login Button Dabanay Par
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Password check karo
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home"); 
                }

                ModelState.AddModelError(string.Empty, "Invalid Login Attempt");
            }

            return View(model); // Fail -> Wapis wahi page errors ke sath
        }

        // 3. LOGOUT Logic
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // 4. ACCESS DENIED (Agar permission na ho)
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}