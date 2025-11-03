using InventoryRepository;
using InventoryRepository.Models;
using InventoryRepository.Models.Extentions;
using InventoryServices;
using InventoryWebApp.Data;
using InventoryWebApp.Utilities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ApplicationDBConext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException();
//builder.Services.AddDbContext<ApplicationDBConext>(options =>
//    options.UseSqlServer(connectionString));
IConfigurationSection IdentityDefaultOptionsSection = builder.Configuration.GetSection("IdentityDefaultOptions");

builder.Services.Configure<IdentityDefaultOptions>(IdentityDefaultOptionsSection);
var identityDefaultOptions = IdentityDefaultOptionsSection.Get<IdentityDefaultOptions>();

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Access and modify password options
    options.Password.RequireDigit = identityDefaultOptions.PasswordRequireDigit;
    options.Password.RequiredLength = identityDefaultOptions.PasswordRequiredLength;
    options.Password.RequireLowercase = identityDefaultOptions.PasswordRequireLowercase;
    options.Password.RequireUppercase = identityDefaultOptions.PasswordRequireLowercase;
    options.Password.RequireNonAlphanumeric = identityDefaultOptions.PasswordRequireNonAlphanumeric;
    options.Password.RequiredUniqueChars = identityDefaultOptions.PasswordRequiredUniqueChars;

    // Access and modify lockout options
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(identityDefaultOptions.LockoutDefaultLockoutTimeSpanInMinutes);
    options.Lockout.MaxFailedAccessAttempts = identityDefaultOptions.LockoutMaxFailedAccessAttempts;
    options.Lockout.AllowedForNewUsers = identityDefaultOptions.LockoutAllowedForNewUsers;

    // Access and modify user options
    options.User.RequireUniqueEmail = identityDefaultOptions.UserRequireUniqueEmail;

    // Access and modify sign-in options
    options.SignIn.RequireConfirmedEmail = identityDefaultOptions.SignInRequireConfirmedEmail;
    options.SignIn.RequireConfirmedAccount = identityDefaultOptions.SignInRequireConfirmedAccount;
    options.SignIn.RequireConfirmedPhoneNumber = identityDefaultOptions.SignInRequireConfirmedPhoneNumber;

    // You can also access other options like ClaimsIdentity, Stores, etc.
})
.AddEntityFrameworkStores<ApplicationDBConext>()
.AddDefaultTokenProviders();
//builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true).AddEntityFrameworkStores<ApplicationDBConext>();
// Add services to the container.


builder.Services.ConfigureApplicationCookie(options =>
{
    // Cookie settings
    options.Cookie.IsEssential = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromDays(100); // Correct way to set expiration
    options.LoginPath = "/Account/SignIn"; // If the LoginPath is not set here, ASP.NET Core will default to /Account/Login
    options.LogoutPath = "/Account/SignOut"; // If the LogoutPath is not set here, ASP.NET Core will default to /Account/Logout
    options.AccessDeniedPath = "/Account/AccessDenied"; // If the AccessDeniedPath is not set here, ASP.NET Core will default to /Account/AccessDenied
    options.SlidingExpiration = true; // Optional: enables sliding expiration
});

// Adding sevices to the ontainer
builder.Services.AddControllersWithViews();
builder.Services.Configure<SuperAdmin>(builder.Configuration.GetSection("SuperAdmin"));
builder.Services.AddScoped<IProductRepo, ProductRepo>();
builder.Services.AddScoped<ICustomerTypeRepo, CustomerTypeRepo>();
builder.Services.AddTransient<IRoles, Roles>();
builder.Services.AddScoped<ICustomerRepo, CustomerRepo>();
builder.Services.AddScoped<IVendorRepo, VendorRepo>();
builder.Services.AddScoped<IOrderRepo, OrderRepo>();
builder.Services.AddScoped<ISalesOrderLineRepo, SalesOrderLineRepo>();
builder.Services.AddScoped<ISalesOrderRepo, SalesOrderRepo>();
builder.Services.AddScoped<IPurchaseOrderLineRepo, PurchaseOrderLineRepo>();
builder.Services.AddScoped<IPurchaseOrderRepo, PurchaseOrderRepo>();
builder.Services.AddTransient<IDbinitializer, Dbinitializer>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDBConext>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var funcdbinit = services.GetRequiredService<IDbinitializer>();
    // Контекст для створення БД чи застосування міграцій
    context.Database.EnsureCreated(); // Створиться БД,якщо не їснує (для розробки)
    //context.Database.Migrate(); // Застосує всі міграції до ЮД
    // DbInitializer.Initialize(context); // Запуск кастомної функції ініціалізації
    DataBaseInit.Initialize(context, funcdbinit).Wait();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseEndpoints(endpoints =>
    endpoints.MapDefaultControllerRoute()
    );
//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
