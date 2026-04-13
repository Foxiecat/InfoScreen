using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Database;

namespace InfoScreen.Api.Extensions;

public static class DatabaseInitializationExtension
{
    public static async Task ApplyMigrationsAndSeedDataAsync(
        this WebApplication app,
        CancellationToken cancellationToken = default
    )
    {
        await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        ILogger logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitialization");

        // Existing migrations are SQL Server-based. Use EnsureCreated for PostgreSQL transition.
        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        bool hasCompanies = await dbContext.Company.AnyAsync(cancellationToken);
        if (hasCompanies)
        {
            return;
        }

        string scriptPath = Path.Combine(AppContext.BaseDirectory, "Database", "insert_companies.sql");
        if (!File.Exists(scriptPath))
        {
            logger.LogWarning("Seed script was not found at path: {ScriptPath}", scriptPath);
            return;
        }

        string sqlScript = await File.ReadAllTextAsync(scriptPath, cancellationToken);
        await dbContext.Database.ExecuteSqlRawAsync(sqlScript, cancellationToken);

        logger.LogInformation("Database initialized and seed script executed.");
    }
}
