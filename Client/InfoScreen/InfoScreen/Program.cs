using InfoScreen.Authentication;
using InfoScreen.Components;
using InfoScreen.Containers;
using InfoScreen.HttpClients;
using InfoScreen.Services;
using Microsoft.AspNetCore.Components.Authorization;

namespace InfoScreen;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents()
            .AddInteractiveWebAssemblyComponents();

        builder.Services.AddScoped<ImageStorageService>();
        builder.Services.AddScoped<ExampleCompanyDataService>();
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
            .AddInteractiveServerRenderMode()
            .AddInteractiveWebAssemblyRenderMode()
            .AddAdditionalAssemblies(typeof(InfoScreen.Client._Imports).Assembly);

        app.UseCors();
        app.Run();
    }
}
