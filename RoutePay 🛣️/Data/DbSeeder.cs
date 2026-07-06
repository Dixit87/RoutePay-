using Microsoft.AspNetCore.Identity;
using RoutePay.Models;

namespace RoutePay.Data
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            // Services fetch karna
            var userManager = service.GetService<UserManager<IdentityUser>>();
            var roleManager = service.GetService<RoleManager<IdentityRole>>();

            // 1. Roles Create Karo (Agar nahi hain to)
            string[] roleNames = { "Admin", "Manager", "Staff" };

            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Admin User Create Karo
            var adminUser = new IdentityUser
            {
                UserName = "admin@routepay.com",
                Email = "admin@routepay.com",
                EmailConfirmed = true,
                PhoneNumber = "9876543210"
            };

            // Check karo agar ye email pehle se hai ya nahi
            var userInDb = await userManager.FindByEmailAsync(adminUser.Email);
            if (userInDb == null)
            {
                // Naya User banao (Password: Admin@123)
                var createPowerUser = await userManager.CreateAsync(adminUser, "Admin@123");

                if (createPowerUser.Succeeded)
                {
                    // Ise 'Admin' role assign karo
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}