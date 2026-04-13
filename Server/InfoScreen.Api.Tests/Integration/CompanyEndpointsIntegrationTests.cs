using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Auth;
using InfoScreen.Api.Features.Companies;
using InfoScreen.Api.Features.Companies.DTOs;
using InfoScreen.Api.Tests.Infrastructure;

namespace InfoScreen.Api.Tests.Integration;

[Collection(ApiIntegrationCollection.Name)]
public class CompanyEndpointsIntegrationTests
{
    private readonly ApiWebApplicationFactory _factory;

    public CompanyEndpointsIntegrationTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetAll_ReturnsCompaniesSortedByName()
    {
        await _factory.ResetDatabaseAsync(db =>
        {
            db.Company.AddRange(
                CreateCompany("Beta Consulting"),
                CreateCompany("Alpha Industries"));
        });
        using HttpClient client = _factory.CreateHttpsClient();

        HttpResponseMessage response = await client.GetAsync("/api/Company");
        List<FirmaResponse>? companies = await response.Content.ReadFromJsonAsync<List<FirmaResponse>>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotNull(companies);
        Assert.Equal(["Alpha Industries", "Beta Consulting"], companies!.Select(c => c.Name).ToList());
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenCompanyIsMissing()
    {
        await _factory.ResetDatabaseAsync();
        using HttpClient client = _factory.CreateHttpsClient();

        HttpResponseMessage response = await client.GetAsync($"/api/Company/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsUnauthorized_WhenNoBearerTokenIsProvided()
    {
        await _factory.ResetDatabaseAsync();
        using HttpClient client = _factory.CreateHttpsClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/Company", CreateRequest("New Company"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_PersistsCompanyAndReturnsCreated_WhenRequestIsAuthorized()
    {
        await _factory.ResetDatabaseAsync(db =>
            SeedAdmin(db, "admin", "Password123!"));
        using HttpClient client = _factory.CreateHttpsClient();

        string token = await LoginAndGetTokenAsync(client, "admin", "Password123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        HttpResponseMessage response = await client.PostAsJsonAsync("/api/Company", CreateRequest("Gamma Systems"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        FirmaResponse? created = await response.Content.ReadFromJsonAsync<FirmaResponse>();
        Assert.NotNull(created);
        Assert.Equal("Gamma Systems", created!.Name);

        using IServiceScope scope = _factory.Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Company? persisted = await dbContext.Company.FindAsync(created.Id);
        Assert.NotNull(persisted);
        Assert.Equal("Gamma Systems", persisted!.Name);
    }

    private static async Task<string> LoginAndGetTokenAsync(
        HttpClient client,
        string name,
        string password)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync("/auth/login", new
        {
            Name = name,
            Password = password
        });

        response.EnsureSuccessStatusCode();
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument json = JsonDocument.Parse(body);
        return json.RootElement.GetProperty("token").GetString() ?? string.Empty;
    }

    private static FirmaRequest CreateRequest(string name) => new()
    {
        Name = name,
        Floor = "3 etg",
        Info = "Reception straight ahead",
        Email = "post@example.com",
        Phone = "12345678",
        Logo = "images/logos/sample.png",
        Map = "images/maps/sample.png"
    };

    private static Company CreateCompany(string name) => new()
    {
        Id = Guid.NewGuid(),
        Name = name,
        Floor = "2 etg",
        Info = "Office info",
        Email = "post@example.com",
        Phone = "12345678",
        Logo = "images/logos/sample.png",
        Map = "images/maps/sample.png"
    };

    private static void SeedAdmin(AppDbContext dbContext, string name, string password)
    {
        dbContext.Admin.Add(new Admin
        {
            Id = Guid.NewGuid(),
            Name = name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        });
    }
}
