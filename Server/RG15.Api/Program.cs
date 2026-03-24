using System.Data;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.IdentityModel.Tokens;
using RG15.Api.Extensions;
using RG15.Api.Features.Auth;
using RG15.Api.Features.Auth.Interfaces;
using RG15.Api.Middleware;
using Scalar.AspNetCore;
using Serilog;

namespace RG15.Api;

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

        app.Run();
    }
}
