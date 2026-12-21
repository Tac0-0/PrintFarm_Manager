using Data_PrintFarm_Manager;
using Data_PrintFarm_Manager.Configurations;
using Data_PrintFarm_Manager.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrintFarm_Manager_Core.Interfaces;
using PrintFarm_Manager_Core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<PrintFarmDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IPrinterService, PrinterService>();
builder.Services.AddScoped<IPrintJobService, PrintJobService>();
builder.Services.AddScoped<IFilamentService, FilamentService>();

builder.Services.AddIdentity<User, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<PrintFarmDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var userManager = services.GetRequiredService<UserManager<User>>();

    await IdentitySeeder.SeedRolesAsync(roleManager);

    var password = app.Configuration["Admin:Password"];
    if (!string.IsNullOrWhiteSpace(password))
        await IdentitySeeder.SeedAdminAsync(userManager, password);
    else
        app.Logger.LogWarning("Admin:Password is not configured. Administrator seeding skipped.");
}

// Optional local test account; credentials come from user secrets.
if (app.Environment.IsDevelopment())
{
    var username = app.Configuration["TestUser:Username"];
    var password = app.Configuration["TestUser:Password"];
    if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password)
        && !string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase))
    {
        using var scope = app.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        if (await userManager.FindByNameAsync(username) == null)
        {
            var result = await userManager.CreateAsync(new User
            {
                UserName = username,
                FirstName = "Test",
                LastName = "User"
            }, password);

            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Printer/Index");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Printer}/{action=Index}/{id?}");

app.Run();
