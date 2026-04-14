using System.Text.Json;
using InfoScreen.Api.Health;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace InfoScreen.Api.Extensions;

public static class HealthCheckExtension
{
    public static void RegisterHealthChecks(this IServiceCollection services)
    {
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"])
            .AddCheck<DatabaseHealthCheck>(
                "postgres",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"])
            .AddCheck<RequiredConfigurationHealthCheck>(
                "config",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"]);
    }

    public static void MapHealthCheckRoutes(this IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = c => c.Tags.Contains("live"),
            ResponseWriter = WriteHealthJson
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = c => c.Tags.Contains("ready"),
            ResponseWriter = WriteHealthJson
        });

        app.MapHealthChecks("/health", new HealthCheckOptions
        {
            Predicate = c => c.Tags.Contains("ready"),
            ResponseWriter = WriteHealthJson
        });
        return;

        static Task WriteHealthJson(HttpContext ctx, HealthReport report)
        {
            ctx.Response.ContentType = "application/json";
            var payload = new
            {
                status = report.Status.ToString(),
                checks = report.Entries.Select(e => new
                {
                    name = e.Key,
                    status = e.Value.Status.ToString(),
                    error = e.Value.Exception?.Message
                })
            };
            return ctx.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}