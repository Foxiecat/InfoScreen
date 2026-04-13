using InfoScreen.Api.Database;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InfoScreen.Api.Health;

public class DatabaseHealthCheck(AppDbContext dbContext) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = new()
    )
    {
        try
        {
            if (await dbContext.Database.CanConnectAsync(cancellationToken))
                return HealthCheckResult.Healthy("Database connection is Healthy");

            return HealthCheckResult.Unhealthy("Database connection is Unhealthy!");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy("Database connection is Unhealthy", ex);
        }
    }
}
