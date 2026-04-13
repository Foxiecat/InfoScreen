namespace InfoScreen.Api.Features.Auth.Interfaces;

public interface ITokenService
{
    string GenerateToken(Admin admin);
    string? ValidateAccessToken(string accessToken);
}
