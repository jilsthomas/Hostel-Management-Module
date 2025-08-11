using HModule;
using Hangfire;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Hangfire.Dashboard;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using HModule.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
    options.User.RequireUniqueEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Add session services
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Add anti-forgery service
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

// Configure authorization
builder.Services.AddAuthorization(options =>
{
    // Temporarily comment out to test if authentication is blocking
    // options.FallbackPolicy = new AuthorizationPolicyBuilder()
    //     .RequireAuthenticatedUser()
    //     .Build();
});

// Add Hangfire services
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();

// Add logging
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
});

var app = builder.Build();

// Log the current environment
app.Logger.LogInformation($"Current Environment: {app.Environment.EnvironmentName}");

// Diagnostic middleware to log all requests
app.Use(async (context, next) =>
{
    app.Logger.LogInformation($"Request: {context.Request.Path} | Method: {context.Request.Method}");
    await next.Invoke();
    app.Logger.LogInformation($"Response: {context.Request.Path} | Status Code: {context.Response.StatusCode}");
});

// Configure the HTTP request pipeline
if (app.Environment.IsProduction())
{
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
            app.Logger.LogError($"Exception at {feature?.Path}: {feature?.Error?.Message}");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.Redirect("/Error404");
        });
    });
    app.UseStatusCodePagesWithReExecute("/Error404");
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire", new DashboardOptions { Authorization = new[] { new HangfireAuthorizationFilter() } });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// Explicit route for Error404
app.MapControllerRoute(
    name: "error",
    pattern: "Error404",
    defaults: new { controller = "Error", action = "Error404" });

// Seed database, roles, and admin user
using (var scope = app.Services.CreateScope())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Starting database migration and seeding...");

    try
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
        logger.LogInformation("Database migrations applied successfully.");

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = { "Admin", "Employee", "FamilyEmployee" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                logger.LogInformation("Creating role: {Role}", role);
                var roleResult = await roleManager.CreateAsync(new IdentityRole(role));
                if (!roleResult.Succeeded)
                {
                    logger.LogError("Failed to create role {Role}: {Errors}", role, string.Join(", ", roleResult.Errors.Select(e => e.Description)));
                    throw new Exception($"Role creation failed for {role}");
                }
            }
        }

        var admin = await userManager.FindByNameAsync("150000");
        if (admin == null)
        {
            logger.LogInformation("Creating Admin user...");
            admin = new User
            {
                UserName = "150000",
                EmployeeId = "EMP001",
                Name = "Admin",
                Gender = Gender.Male,
                Email = "admin@contactlyapp.com",
                NormalizedUserName = "150000".ToUpper(),
                NormalizedEmail = "ADMIN@CONTACTLYAPP.COM".ToUpper(),
                Department = "Administration",
                EmailConfirmed = true,
                LockoutEnabled = false,
                Designation = "Manager",
                IsMarried = true,
                IsDeleted = false
            };
            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
            else
            {
                logger.LogError("Failed to create admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                throw new Exception($"Admin user creation failed");
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during database migration or seeding");
        throw;
    }
}

// Schedule Hangfire job
RecurringJob.AddOrUpdate("status-reminder", () => StatusReminder.Run(app.Services), "0 0 7 * *");

app.Run();

public class HangfireAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return httpContext.User.IsInRole("Admin");
    }
}

public static class StatusReminder
{
    public static async Task Run(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var currentMonth = DateTime.Now.ToString("yyyy-MM");
        var dayOfMonth = DateTime.Now.Day;

        if (dayOfMonth >= 5 && dayOfMonth <= 10)
        {
            var usersWithAssignments = await context.HMAssignments
                .Where(a => a.IsActive && !a.IsDeleted)
                .Select(a => a.EmployeeId)
                .Distinct()
                .ToListAsync();

            var submittedUserIds = await context.HMMonthlyStatuses
                .Where(s => s.MonthYear == currentMonth && !s.IsDeleted)
                .Select(s => s.EmployeeId)
                .ToListAsync();

            var usersNeedingReminder = await context.HMUsers
                .Where(u => usersWithAssignments.Contains(u.Id) && !submittedUserIds.Contains(u.Id) && !u.IsDeleted)
                .ToListAsync();

            foreach (var user in usersNeedingReminder)
            {
                context.HMNotifications.Add(new Notification
                {
                    EmployeeId = user.Id,
                    Message = $"Please submit your monthly hostel status for {currentMonth} by the 10th.",
                    Type = "Reminder",
                    IsRead = false,
                    CreatedDate = DateTime.Now
                });
            }

            await context.SaveChangesAsync();
        }
    }
}