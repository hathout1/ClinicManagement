using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var filesPath = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");

            var pendingMigrations = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(pendingMigrations.Count > 0)
            {
                logger.LogInformation($"Applying {pendingMigrations.Count} Pending Migrations.");
                await dbContext.Database.MigrateAsync();
            }

            await ClinicDataSeeder.SeedAsync(dbContext, filesPath, logger);
        }
    }
}
