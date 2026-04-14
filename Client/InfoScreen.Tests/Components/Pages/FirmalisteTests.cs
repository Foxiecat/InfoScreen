using System.Net;
using System.Net.Http.Json;
using Bunit;
using Bunit.TestDoubles;
using InfoScreen.Components;
using InfoScreen.Components.Pages;
using InfoScreen.Containers;
using InfoScreen.HttpClients;
using InfoScreen.Models;
using InfoScreen.Tests.TestDoubles;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Company = InfoScreen.Models.Company;

namespace InfoScreen.Tests.Components.Pages;

public class FirmalisteTests : TestContext
{
    [Fact]
    public void OnInitialized_LoadsCompaniesAndRendersCards()
    {
        var companies = CreateCompanies();
        var state = SetupServices(companies);

        var cut = RenderPage();

        cut.WaitForAssertion(() =>
            Assert.Equal(companies.Count, cut.FindComponents<Stub<CompanyCard>>().Count)
        );
        Assert.Equal(companies.Count, state.Values.Count);
    }

    [Fact]
    public async Task SearchFromTopbar_FiltersCompanyCards()
    {
        var companies = CreateCompanies();
        SetupServices(companies);

        var cut = RenderPage();
        cut.WaitForAssertion(() =>
            Assert.Equal(companies.Count, cut.FindComponents<Stub<CompanyCard>>().Count)
        );

        var topbarStub = cut.FindComponent<Stub<Topbar>>();
        var onSearch = topbarStub.Instance.Parameters.Get(x => x.OnSearch);

        await cut.InvokeAsync(() => onSearch.InvokeAsync("beta"));

        cut.WaitForAssertion(() => Assert.Single(cut.FindComponents<Stub<CompanyCard>>()));
        var visibleCompany = cut.FindComponent<Stub<CompanyCard>>()
            .Instance.Parameters.Get(x => x.Company);
        Assert.Equal("Beta Consulting", visibleCompany.Name);
    }

    [Fact]
    public async Task ClickingCard_SetsCurrentCompanyAndNavigatesToDetails()
    {
        var companies = CreateCompanies();
        var state = SetupServices(companies);
        var expected = companies[0];

        var cut = RenderPage();
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindComponents<Stub<CompanyCard>>().Count));

        var cardStub = cut.FindComponents<Stub<CompanyCard>>()[0];
        var onClick = cardStub.Instance.Parameters.Get(x => x.OnClick);

        await cut.InvokeAsync(() => onClick.InvokeAsync(expected));

        var navigation = Services.GetRequiredService<NavigationManager>();
        Assert.EndsWith($"/{expected.Id}", navigation.Uri, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(expected.Id, state.Value?.Id);
    }

    private IRenderedComponent<CompanyList> RenderPage()
    {
        this.AddTestAuthorization();
        ComponentFactories.AddStub<Topbar>();
        ComponentFactories.AddStub<CompanyCard>();
        return RenderComponent<CompanyList>();
    }

    private CompanyStateContainer SetupServices(List<Company> companies)
    {
        var state = new CompanyStateContainer();
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?> { ["UiSettings:KioskMode"] = "false" }
            )
            .Build();

        Services.AddSingleton(state);
        Services.AddSingleton(configuration);
        Services.AddSingleton(CreateCompanyHttpClient(companies));
        return state;
    }

    private static CompanyHttpClient CreateCompanyHttpClient(List<Company> companies)
    {
        var handler = new FakeHttpMessageHandler(
            (request, _) =>
            {
                if (
                    request.Method == HttpMethod.Get
                    && request.RequestUri?.AbsoluteUri == "https://api.rg15.test/api/Company"
                )
                {
                    return Task.FromResult(
                        new HttpResponseMessage(HttpStatusCode.OK)
                        {
                            Content = JsonContent.Create(companies),
                        }
                    );
                }

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            }
        );

        HttpClient httpClient = new(handler) { BaseAddress = new Uri("https://api.rg15.test/") };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ApiSettings:BaseUrl"] = "https://api.rg15.test",
                }
            )
            .Build();

        return new CompanyHttpClient(
            httpClient,
            null!,
            NullLogger<CompanyHttpClient>.Instance,
            configuration
        );
    }

    private static List<Company> CreateCompanies() =>
        [
            new Company
            {
                Id = Guid.NewGuid(),
                Name = "Alpha Industries",
                Logo = "images/logos/alpha.png",
                Email = "alpha@rg15.no",
                Phone = "11111111",
                Floor = "1",
                Info = "Alpha info",
                Map = "images/maps/alpha.png",
            },
            new Company
            {
                Id = Guid.NewGuid(),
                Name = "Beta Consulting",
                Logo = "images/logos/beta.png",
                Email = "beta@rg15.no",
                Phone = "22222222",
                Floor = "2",
                Info = "Beta info",
                Map = "images/maps/beta.png",
            },
        ];
}
