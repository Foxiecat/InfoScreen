using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using RG15.Api.Features.Auth.Interfaces;
using Microsoft.Extensions.Logging;

namespace RG15.Api.Features.Auth;

public class TokenService(IConfiguration config, ILogger<TokenService> logger) : ITokenService
{
    public string GenerateToken(Admin admin)
    {
        try
        {
            logger.LogInformation("Generating token for admin: {AdminId}", admin.Id);
            
            List<Claim> claims =
            [
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new(ClaimTypes.NameIdentifier, admin.Id.ToString()),
                new(ClaimTypes.Name, admin.Name),
            ];

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    config["JWT:Key"] ?? throw new NoNullAllowedException("Jwt Key missing!")
                )
            );

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new(
                issuer: config["JWT:Issuer"],
                audience: config["JWT:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(
                    double.Parse(
                        config["JWT:ExpiryHours"]
                            ?? throw new NoNullAllowedException(
                                "JWT:ExpiryHours missing from appsettings.json!"
                            )
                    )
                ),
                signingCredentials: credentials
            );

            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            logger.LogInformation("Token generated successfully for admin: {AdminId}", admin.Id);
            return tokenString;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to generate token for admin: {AdminId}", admin.Id);
            throw;
        }
    }

    public string ValidateAccessToken(string accessToken)
    {
        try
        {
            JwtSecurityTokenHandler tokenHandler = new();
            SymmetricSecurityKey key = new(
                Encoding.UTF8.GetBytes(config["JWT:Key"] ?? throw new InvalidOperationException())
            );

            tokenHandler.ValidateToken(
                accessToken,
                new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    IssuerSigningKey = key,
                    ValidIssuer = config["JWT:Issuer"],
                    ValidAudience = config["JWT:Audience"],
                    ClockSkew = TimeSpan.Zero,
                },
                out SecurityToken validatedToken
            );

            JwtSecurityToken jwtToken = (JwtSecurityToken)validatedToken;

            string userId = jwtToken
                .Claims.First(claim => claim.Type == ClaimTypes.NameIdentifier)
                .Value;
            
            logger.LogInformation("Token validated successfully for user: {UserId}", userId);
            return userId;
        }
        catch (SecurityTokenExpiredException)
        {
            logger.LogWarning("Token validation failed: Token expired");
            throw new UnauthorizedAccessException("Token has expired");
        }
        catch (SecurityTokenInvalidSignatureException)
        {
            logger.LogWarning("Token validation failed: Invalid signature");
            throw new UnauthorizedAccessException("Invalid token signature");
        }
        catch (SecurityTokenException ex)
        {
            logger.LogWarning(ex, "Token validation failed: Security token exception");
            throw new UnauthorizedAccessException("Invalid token");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Token validation failed: Unexpected error");
            throw new UnauthorizedAccessException("Token validation failed");
        }
    }
}
