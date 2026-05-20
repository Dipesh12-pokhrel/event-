using CommunityEventSystem.Infrastructure.Identity;
using CommunityEventSystem.Infrastructure.Persistence;
using CommunityEventSystem.Infrastructure.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventSystem.Web.Services;

public static class DatabaseBootstrap
{
    public static async Task InitializeAsync(WebApplication app)
    {
        var health = app.Services.GetRequiredService<DatabaseHealthState>();
        var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseBootstrap");
        var connectionString = app.Configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            health.SetFailed("Connection string 'DefaultConnection' is missing in appsettings.json.");
            logger.LogError("Missing DefaultConnection connection string.");
            return;
        }

        const int maxAttempts = 5;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

                if (!await context.Database.CanConnectAsync())
                {
                    throw new InvalidOperationException(
                        "Cannot connect to SQL Server. Ensure LocalDB is installed and run: sqllocaldb start MSSQLLocalDB");
                }

                await SeedData.InitializeAsync(context, userManager, roleManager);
                health.SetReady("SQL Server · CommunityEventSystemDb");
                logger.LogInformation("Database initialized successfully on attempt {Attempt}.", attempt);
                return;
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Database initialization attempt {Attempt}/{Max} failed.", attempt, maxAttempts);
                if (attempt == maxAttempts)
                {
                    health.SetFailed(
                        "Database unavailable. Install SQL Server LocalDB and run: sqllocaldb start MSSQLLocalDB");
                    return;
                }

                await Task.Delay(TimeSpan.FromSeconds(attempt * 2));
            }
        }
    }
}
