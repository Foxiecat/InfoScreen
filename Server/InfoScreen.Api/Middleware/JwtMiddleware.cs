using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using InfoScreen.Api.Features.Auth.Interfaces;

namespace InfoScreen.Api.Middleware;

public class JwtMiddleware(ITokenService tokenService, ILogger<JwtMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
        
        if (authHeader != null && authHeader.StartsWith("Bearer "))
        {
            var token = authHeader.Substring("Bearer ".Length).Trim();
            
            try
            {
                string? userId = tokenService.ValidateAccessToken(token);
                if (!string.IsNullOrEmpty(userId))
                {
                    logger.LogInformation("Successfully authenticated user: {UserId}", userId);
                    context.Items["UserId"] = userId;
                }
                else
                {
                    logger.LogWarning("Token validation returned empty user ID");
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Token validation failed in JwtMiddleware");
                // Don't throw here - let the built-in authentication handle the 401 response
            }
        }

        await next(context);
    }
}
