using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Auth;
using System.Security.Claims;

namespace InfoScreen.Api.Tests.Unit;

public class RegisterEndpointTests
{
    [Fact]
    public async Task HandleAsync_ReturnsUnauthorized_WhenAdminExists_AndUserIsAnonymous()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        dbContext.Admin.Add(new Admin
        {
            Id = Guid.NewGuid(),
            Name = "existing-admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!")
        });
        await dbContext.SaveChangesAsync();

        RegisterEndpoint sut = CreateSut(dbContext, isAuthenticated: false);

        IResult result = await sut.HandleAsync(new RegisterRequest("new-admin", "AnotherPassword123!"));

        Assert.IsType<UnauthorizedHttpResult>(result);
    }

    [Fact]
    public async Task HandleAsync_ReturnsBadRequest_WhenNameOrPasswordIsMissing()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        RegisterEndpoint sut = CreateSut(dbContext, isAuthenticated: false);

        IResult result = await sut.HandleAsync(new RegisterRequest("", "   "));

        BadRequest<string> badRequest = Assert.IsType<BadRequest<string>>(result);
        Assert.Equal("Name and password are required.", badRequest.Value);

        int adminCount = await dbContext.Admin.CountAsync();
        Assert.Equal(0, adminCount);
    }

    [Fact]
    public async Task HandleAsync_ReturnsBadRequest_WhenAdminNameAlreadyExists()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        dbContext.Admin.Add(new Admin
        {
            Id = Guid.NewGuid(),
            Name = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!")
        });
        await dbContext.SaveChangesAsync();

        RegisterEndpoint sut = CreateSut(dbContext, isAuthenticated: true);

        IResult result = await sut.HandleAsync(new RegisterRequest("admin", "AnotherPassword123!"));

        BadRequest<string> badRequest = Assert.IsType<BadRequest<string>>(result);
        Assert.Equal("Admin with this name already exists.", badRequest.Value);

        int adminCount = await dbContext.Admin.CountAsync();
        Assert.Equal(1, adminCount);
    }

    [Fact]
    public async Task HandleAsync_CreatesInitialAdmin_WhenNoAdminsExist_AndUserIsAnonymous()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        RegisterEndpoint sut = CreateSut(dbContext, isAuthenticated: false);

        IResult result = await sut.HandleAsync(new RegisterRequest("initial-admin", "Password123!"));

        Ok<string> ok = Assert.IsType<Ok<string>>(result);
        Assert.Equal("Admin registered successfully.", ok.Value);

        Admin? created = await dbContext.Admin.SingleOrDefaultAsync(admin => admin.Name == "initial-admin");
        Assert.NotNull(created);
        Assert.True(BCrypt.Net.BCrypt.Verify("Password123!", created!.PasswordHash));
    }

    [Fact]
    public async Task HandleAsync_CreatesAdmin_WhenAdminExists_AndUserIsAuthenticated()
    {
        using AppDbContext dbContext = TestDbContextFactory.Create();
        dbContext.Admin.Add(new Admin
        {
            Id = Guid.NewGuid(),
            Name = "existing-admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!")
        });
        await dbContext.SaveChangesAsync();

        RegisterEndpoint sut = CreateSut(dbContext, isAuthenticated: true);

        IResult result = await sut.HandleAsync(new RegisterRequest("new-admin", "AnotherPassword123!"));

        Ok<string> ok = Assert.IsType<Ok<string>>(result);
        Assert.Equal("Admin registered successfully.", ok.Value);

        Admin? created = await dbContext.Admin.SingleOrDefaultAsync(admin => admin.Name == "new-admin");
        Assert.NotNull(created);
        Assert.True(BCrypt.Net.BCrypt.Verify("AnotherPassword123!", created!.PasswordHash));
    }

    private static RegisterEndpoint CreateSut(AppDbContext dbContext, bool isAuthenticated)
    {
        ServiceCollection services = new();
        services.AddSingleton(dbContext);
        services.AddLogging();

        IServiceProvider provider = services.BuildServiceProvider();
        ClaimsIdentity identity = isAuthenticated
            ? new ClaimsIdentity([new Claim(ClaimTypes.Name, "unit-test-admin")], "TestAuth")
            : new ClaimsIdentity();

        DefaultHttpContext httpContext = new()
        {
            RequestServices = provider,
            User = new ClaimsPrincipal(identity)
        };
        IHttpContextAccessor accessor = new HttpContextAccessor { HttpContext = httpContext };
        return new RegisterEndpoint(accessor, NullLogger<RegisterEndpoint>.Instance);
    }
}
