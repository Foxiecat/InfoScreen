using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Auth;
using InfoScreen.Api.Features.Auth.Interfaces;
using System.Security.Claims;

namespace InfoScreen.Api.Tests.Unit;

public class LoginEndpointTests
{
    [Fact]
    public async Task HandleAsync_ReturnsUnauthorized_WhenAdminDoesNotExist()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        LoginEndpoint sut = CreateSut(dbContext, new StubTokenService("unused-token"));

        IResult result = await sut.HandleAsync(new LoginRequest("missing-admin", "Password123!"));

        Assert.IsType<UnauthorizedHttpResult>(result);
    }

    [Fact]
    public async Task HandleAsync_ReturnsUnauthorized_WhenPasswordIsInvalid()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        dbContext.Admin.Add(new Admin
        {
            Id = Guid.NewGuid(),
            Name = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword123!")
        });
        await dbContext.SaveChangesAsync();

        LoginEndpoint sut = CreateSut(dbContext, new StubTokenService("unused-token"));

        IResult result = await sut.HandleAsync(new LoginRequest("admin", "WrongPassword123!"));

        Assert.IsType<UnauthorizedHttpResult>(result);
    }

    [Fact]
    public async Task HandleAsync_ReturnsOkWithToken_WhenCredentialsAreValid()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        Admin admin = new()
        {
            Id = Guid.NewGuid(),
            Name = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!")
        };
        dbContext.Admin.Add(admin);
        await dbContext.SaveChangesAsync();

        StubTokenService tokenService = new("test-token");
        LoginEndpoint sut = CreateSut(dbContext, tokenService);

        IResult result = await sut.HandleAsync(new LoginRequest("admin", "Password123!"));

        IStatusCodeHttpResult status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status200OK, status.StatusCode);

        IValueHttpResult valueResult = Assert.IsAssignableFrom<IValueHttpResult>(result);
        Assert.NotNull(valueResult.Value);
        string? token = valueResult.Value.GetType().GetProperty("Token")?.GetValue(valueResult.Value) as string;
        Assert.Equal("test-token", token);
        Assert.Equal(admin.Id, tokenService.LastGeneratedAdminId);
    }

    private static LoginEndpoint CreateSut(AppDbContext dbContext, ITokenService tokenService)
    {
        ServiceCollection services = new();
        services.AddSingleton(dbContext);
        services.AddSingleton(tokenService);
        services.AddLogging();

        IServiceProvider provider = services.BuildServiceProvider();
        DefaultHttpContext httpContext = new()
        {
            RequestServices = provider,
            User = new ClaimsPrincipal(new ClaimsIdentity())
        };
        IHttpContextAccessor accessor = new HttpContextAccessor { HttpContext = httpContext };
        return new LoginEndpoint(accessor, NullLogger<LoginEndpoint>.Instance);
    }

    private sealed class StubTokenService(string token) : ITokenService
    {
        public Guid? LastGeneratedAdminId { get; private set; }

        public string GenerateToken(Admin admin)
        {
            LastGeneratedAdminId = admin.Id;
            return token;
        }

        public string ValidateAccessToken(string accessToken) => "stub-user-id";
    }
}
