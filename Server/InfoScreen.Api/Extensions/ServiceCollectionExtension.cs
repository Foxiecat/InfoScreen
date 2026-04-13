using System.Reflection;
using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Database;
using InfoScreen.Api.Database.Health;
using InfoScreen.Api.Features.Shared.Interfaces;
using InfoScreen.Api.Util;

namespace InfoScreen.Api.Extensions;

/// <summary>
/// Extension class for adding services to program.
/// </summary>
public static class ServiceCollectionExtension
{
    public static void RegisterMappers(this IServiceCollection services, Assembly? assembly = null)
    {
        assembly ??= Types.Program.Assembly;

        List<Type> mapperTypes =
        [
            .. assembly
                .GetTypes()
                .Where(type =>
                    type is { IsClass: true, IsAbstract: false }
                    && type.GetInterfaces()
                        .Any(i =>
                            i.IsGenericType && i.GetGenericTypeDefinition() == Types.IBaseMapper
                        )
                ),
        ];

        foreach (Type mapperType in mapperTypes)
        {
            Type interfaceType = mapperType.GetInterfaces()[0];
            services.AddScoped(interfaceType, mapperType);
        }
    }

    public static void RegisterDatabase(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing."
            );

        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("Database Health Check");
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
    }
}
