using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Auth;
using InfoScreen.Api.Tests.Infrastructure;

namespace InfoScreen.Api.Tests.Integration;

[Collection(ApiIntegrationCollection.Name)]
public class AuthEndpointsIntegrationTests
{
    private readonly ApiWebApplicationFactory _factory;

    public AuthEndpointsIntegrationTests(ApiWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_ReturnsUnauthorized_WhenAdminDoesNotExist()
    {
        await _factory.ResetDatabaseAsync();
        using HttpClient client = _factory.CreateHttpsClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/auth/login", new
        {
            Name = "missing-admin",
            Password = "wrong-password"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_ReturnsToken_WhenCredentialsAreValid()
    {
        await _factory.ResetDatabaseAsync(db =>
            SeedAdmin(db, "admin", "Password123!"));
        using HttpClient client = _factory.CreateHttpsClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/auth/login", new
        {
            Name = "admin",
            Password = "Password123!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        string token = await ExtractTokenAsync(response);
        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public async Task Register_CreatesInitialAdmin_WhenNoAdminsExist_AndNoBearerToken()
    {
        await _factory.ResetDatabaseAsync();
        using HttpClient client = _factory.CreateHttpsClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/auth/register", new
        {
            Name = "new-admin",
            Password = "Password123!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using IServiceScope scope = _factory.Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        bool exists = dbContext.Admin.Any(admin => admin.Name == "new-admin");
        Assert.True(exists);
    }

    [Fact]
    public async Task Register_ReturnsUnauthorized_WhenAdminExists_AndNoBearerTokenIsProvided()
    {
        await _factory.ResetDatabaseAsync(db =>
            SeedAdmin(db, "admin", "Password123!"));
        using HttpClient client = _factory.CreateHttpsClient();

        HttpResponseMessage response = await client.PostAsJsonAsync("/auth/register", new
        {
            Name = "new-admin",
            Password = "Password123!"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Register_CreatesAdmin_WhenRequestIsAuthorized()
    {
        await _factory.ResetDatabaseAsync(db =>
            SeedAdmin(db, "admin", "Password123!"));
        using HttpClient client = _factory.CreateHttpsClient();

        string token = await LoginAndGetTokenAsync(client, "admin", "Password123!");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        HttpResponseMessage response = await client.PostAsJsonAsync("/auth/register", new
        {
            Name = "new-admin",
            Password = "AnotherStrongPassword!"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using IServiceScope scope = _factory.Services.CreateScope();
        AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        bool exists = dbContext.Admin.Any(admin => admin.Name == "new-admin");
        Assert.True(exists);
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
        return await ExtractTokenAsync(response);
    }

    private static async Task<string> ExtractTokenAsync(HttpResponseMessage response)
    {
        string body = await response.Content.ReadAsStringAsync();
        using JsonDocument json = JsonDocument.Parse(body);

        if (json.RootElement.TryGetProperty("token", out JsonElement token))
        {
            return token.GetString() ?? string.Empty;
        }

        return json.RootElement.GetProperty("Token").GetString() ?? string.Empty;
    }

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
