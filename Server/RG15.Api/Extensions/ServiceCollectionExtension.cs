using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using RG15.Api.Database;
using RG15.Api.Database.Health;
using RG15.Api.Features.Shared.Interfaces;
using RG15.Api.Util;

namespace RG15.Api.Extensions;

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
        services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("Database Health Check");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
        );
    }
}
