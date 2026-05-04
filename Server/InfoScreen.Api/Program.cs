using InfoScreen.Api.Extensions;
using InfoScreen.Api.Middleware;
using Scalar.AspNetCore;
using Serilog;

namespace InfoScreen.Api;

public class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration().CreateBootstrapLogger();

        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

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

        builder.Services.RegisterHealthChecks();

        var app = builder.Build();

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

        app.MapHealthCheckRoutes();

        app.Run();
    }
}
