using System.Reflection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using InfoScreen.Api.Features.Auth;
using InfoScreen.Api.Features.Shared.Interfaces;
using InfoScreen.Api.Util;

namespace InfoScreen.Api.Extensions;

public static class BaseEndpointServiceCollection
{
    public static void AddEndpoints(this IServiceCollection services, Assembly? assembly = null)
    {
        assembly ??= Types.Program.Assembly;

        ServiceDescriptor[] endpointServiceDescriptors =
        [
            .. assembly
                .DefinedTypes.Where(type =>
                    type is { IsAbstract: false, IsInterface: false }
                    && type.IsAssignableTo(Types.IBaseEndpoint)
                )
                .Select(type => ServiceDescriptor.Transient(Types.IBaseEndpoint, type)),
        ];

        services.TryAddEnumerable(endpointServiceDescriptors);
    }

    public static IApplicationBuilder MapEndpoints(
        this WebApplication app,
        RouteGroupBuilder? routeGroupBuilder = null
    )
    {
        IEnumerable<IBaseEndpoint> endpoints = app.Services.GetRequiredService<
            IEnumerable<IBaseEndpoint>
        >();

        IEndpointRouteBuilder builder = (IEndpointRouteBuilder?)routeGroupBuilder ?? app;

        foreach (IBaseEndpoint endpoint in endpoints)
        {
            endpoint.Configure(builder);
        }

        return app;
    }
}
