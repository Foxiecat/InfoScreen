using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using InfoScreen.Api.Features.Auth;

namespace InfoScreen.Api.Tests.Unit;

public class TokenServiceTests
{
    [Fact]
    public void GenerateToken_AndValidateAccessToken_RoundTripsAdminId()
    {
        IConfiguration config = CreateJwtConfiguration();
        TokenService sut = new(config, NullLogger<TokenService>.Instance);
        Admin admin = new()
        {
            Id = Guid.NewGuid(),
            Name = "admin",
            PasswordHash = "hashed-password"
        };

        string token = sut.GenerateToken(admin);
        string userId = sut.ValidateAccessToken(token);

        Assert.False(string.IsNullOrWhiteSpace(token));
        Assert.Equal(admin.Id.ToString(), userId);
    }

    [Fact]
    public void ValidateAccessToken_ThrowsUnauthorizedAccessException_ForInvalidToken()
    {
        IConfiguration config = CreateJwtConfiguration();
        TokenService sut = new(config, NullLogger<TokenService>.Instance);

        Assert.Throws<UnauthorizedAccessException>(() => sut.ValidateAccessToken("not-a-valid-jwt"));
    }

    private static IConfiguration CreateJwtConfiguration() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWT:Key"] = "Earphone0-Poise0-Wisdom2-Reverse1-Wreckage2",
                ["JWT:Issuer"] = "InfoScreen.Api",
                ["JWT:Audience"] = "InfoScreen.Client",
                ["JWT:ExpiryHours"] = "10"
            })
            .Build();
}
