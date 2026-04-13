using Microsoft.AspNetCore.Components.Authorization;
using InfoScreen.Client.Authentication;
using InfoScreen.Client.Components;
using InfoScreen.Client.Containers;
using InfoScreen.Client.HttpClients;
using InfoScreen.Client.Services;

namespace InfoScreen.Client;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddScoped<ImageStorageService>();
        builder.Services.AddScoped<CompanyStateContainer>();
        builder.Services.AddScoped<AuthorizationMessageHandler>();
        builder.Services.AddScoped<CustomAuthenticationStateProvider>();
        builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
            sp.GetRequiredService<CustomAuthenticationStateProvider>());

        builder.Services.AddAuthorizationCore();
        builder.Services.AddCascadingAuthenticationState();

        builder.Services.AddDataProtection();

        builder.Services.AddHttpClient<CompanyHttpClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]))
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

        builder.Services.AddHttpClient<AuthHttpClient>(client =>
            client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"]))
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

        builder.Services.AddCors(options =>
        {
            // TODO: Add Origin URL to docker compose
            options.AddDefaultPolicy(policy =>
                policy.WithOrigins("http://localhost:8080")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });

        var app = builder.Build();

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.UseCors();
        app.Run();
    }
}
