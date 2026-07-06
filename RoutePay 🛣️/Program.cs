using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RoutePay.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// 1. Database Connection (Ye aapka purana wala hi hai)
builder.Services.AddDbContext<RoutePayDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- 2. SECURITY (IDENTITY) SERVICE ADD KAREIN (YE NAYA HAI) ---
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options => {
    // Password Settings (Testing ke liye simple rakha hai)
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 4; // Kam se kam 4 digit ka password
})
.AddEntityFrameworkStores<RoutePayDbContext>() // Identity ko batana ki data kahan rakhna hai
.AddDefaultTokenProviders();

// Login Path Setup (Agar bina login koi page khole to yahan bhejo)
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// --- 3. AUTHENTICATION MIDDLEWARE (YE LINE BAHUT ZAROORI HAI) ---
app.UseAuthentication(); // Pehle Pehchan (Identity Card Check)
app.UseAuthorization();  // Fir Permission (Gate Pass Check)
// ---------------------------------------------------------------

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Tracking}/{action=Index}/{id?}")
    .WithStaticAssets();
// --- 4. SEED DATA (YE CODE APP START HONE PAR USER BANAYEGA) ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Seeder class ko call kar rahe hain
        await DbSeeder.SeedRolesAndAdminAsync(services);
    }
    catch (Exception ex)
    {
        // Agar koi error aaye to log karo
        Console.WriteLine("Error seeding DB: " + ex.Message);
    }
}
// -------------------------------------------------------------

app.Run();