using Microsoft.AspNetCore.Components.Authorization;
using RG15.Client.Authentication;
using RG15.Client.Components;
using RG15.Client.Containers;
using RG15.Client.HttpClients;

namespace RG15.Client;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddScoped<CustomAuthenticationStateProvider>();
        builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
            sp.GetRequiredService<CustomAuthenticationStateProvider>());

        builder.Services.AddAuthorizationCore();
        builder.Services.AddCascadingAuthenticationState();

        builder.Services.AddDataProtection();

        builder.Services.AddScoped<AuthorizationMessageHandler>();

        builder.Services.AddHttpClient<FirmaHttpClient>(client =>
                client.BaseAddress = new Uri(builder.Configuration["ApiSettings:ApiUrl"]))
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

        builder.Services.AddHttpClient<AuthHttpClient>(client =>
            client.BaseAddress = new Uri(builder.Configuration["ApiSettings:ApiUrl"]))
            .AddHttpMessageHandler<AuthorizationMessageHandler>();

        builder.Services.AddScoped<FirmaStateContainer>();

        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.WithOrigins("http://localhost:5120") // your Blazor app's port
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
