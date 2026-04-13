using System.Text.Json;
using InfoScreen.Api.Extensions;
using InfoScreen.Api.Health;
using InfoScreen.Api.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Scalar.AspNetCore;
using Serilog;

namespace InfoScreen.Api;

public class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration().CreateBootstrapLogger();

        var builder = WebApplication.CreateBuilder(args);

        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        // Add services to the container.
        builder.Services.AddControllers();
        builder.Services.AddEndpoints();

        builder.Services.RegisterMappers();
        builder.Services.RegisterDatabase(builder.Configuration);

        builder.Services.AddJwtServices(builder.Configuration);
        builder.Services.AddHttpContextAccessor();

        builder.Services.AddProblemDetails();
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddScoped<RequestLoggingMiddleware>();

        builder.Host.UseSerilog(
            (context, config) => config.ReadFrom.Configuration(context.Configuration));

        builder.Services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["live"])
            .AddCheck<DatabaseHealthCheck>(
                "postgres",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"])
            .AddCheck<RequiredConfigurationHealthCheck>(
                "config",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"]);


        var app = builder.Build();
        app.ApplyMigrationsAndSeedDataAsync().GetAwaiter().GetResult();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseMiddleware<RequestLoggingMiddleware>();
        app.UseMiddleware<JwtMiddleware>();
        app.UseExceptionHandler();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();
        app.MapEndpoints();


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

        app.Run();
    }
}
