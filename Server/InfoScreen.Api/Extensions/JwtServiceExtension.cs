using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using InfoScreen.Api.Features.Auth;
using InfoScreen.Api.Features.Auth.Interfaces;
using InfoScreen.Api.Middleware;

namespace InfoScreen.Api.Extensions;

public static class JwtServiceExtension
{
    public static void AddJwtServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<JwtMiddleware>();

        services.AddAuthentication(configureOptions =>
            {
                configureOptions.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                configureOptions.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                configureOptions.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                byte[] secretInBytes = Encoding.UTF8.GetBytes(config["JWT:Key"]
                                                              ?? throw new NullReferenceException("Missing JWT:Key"));
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    IssuerSigningKey = new SymmetricSecurityKey(secretInBytes),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = config["JWT:Issuer"],
                    ValidAudience = config["JWT:Audience"]
                };
            });
        services.AddAuthorization();

    }
}