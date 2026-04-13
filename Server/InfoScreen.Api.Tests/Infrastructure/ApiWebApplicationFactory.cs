using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using InfoScreen.Api;
using InfoScreen.Api.Database;

namespace InfoScreen.Api.Tests.Infrastructure;

public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"rg15-api-tests-{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var sqlServerAssembly = typeof(SqlServerDbContextOptionsExtensions).Assembly;

            // Remove SQL Server provider registrations from the application startup.
            for (var i = services.Count - 1; i >= 0; i--)
            {
                ServiceDescriptor descriptor = services[i];
                Type? implementationType = descriptor.ImplementationType;
                object? implementationInstance = descriptor.ImplementationInstance;

                if (descriptor.ServiceType.Assembly == sqlServerAssembly
                    || implementationType?.Assembly == sqlServerAssembly
                    || implementationInstance?.GetType().Assembly == sqlServerAssembly)
                {
                    services.RemoveAt(i);
                }
            }

            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));
        });
    }

    public HttpClient CreateHttpsClient() =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

    public async Task ResetDatabaseAsync(Action<AppDbContext>? seed = null)
    {
        using IServiceScope scope = Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();

        seed?.Invoke(dbContext);
        await dbContext.SaveChangesAsync();
    }
}
