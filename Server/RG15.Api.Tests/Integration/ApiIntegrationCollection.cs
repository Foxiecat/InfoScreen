using RG15.Api.Tests.Infrastructure;

namespace RG15.Api.Tests.Integration;

[CollectionDefinition(Name, DisableParallelization = true)]
public class ApiIntegrationCollection : ICollectionFixture<ApiWebApplicationFactory>
{
    public const string Name = "Api Integration";
}
