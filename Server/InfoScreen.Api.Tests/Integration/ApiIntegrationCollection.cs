using InfoScreen.Api.Tests.Infrastructure;

namespace InfoScreen.Api.Tests.Integration;

[CollectionDefinition(Name, DisableParallelization = true)]
public class ApiIntegrationCollection : ICollectionFixture<ApiWebApplicationFactory>
{
    public const string Name = "Api Integration";
}
