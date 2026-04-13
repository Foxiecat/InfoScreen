using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InfoScreen.Api.Health;

public class RequiredConfigurationHealthCheck(IConfiguration config) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = new CancellationToken())
    {
        string[] required =
        [
            "ConnectionStrings:DefaultConnection",
            "JWT:Key",
            "JWT:Issuer",
            "JWT:Audience"
        ];

        string[] missing = required.Where(k => string.IsNullOrWhiteSpace(config[k])).ToArray();

        if (missing.Length == 0)
            return await Task.FromResult(HealthCheckResult.Healthy("Required config is present"));

        return await Task.FromResult(HealthCheckResult.Unhealthy(
            $"Missing config: {string.Join(", ", missing)}"));
    }
}