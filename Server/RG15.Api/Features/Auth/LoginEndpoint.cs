using Microsoft.EntityFrameworkCore;
using RG15.Api.Database;
using RG15.Api.Features.Auth.Interfaces;
using RG15.Api.Features.Shared;

namespace RG15.Api.Features.Auth;

public record LoginRequest(string Name, string Password);

public class LoginEndpoint(IHttpContextAccessor accessor, ILogger<LoginEndpoint> logger)
    : BaseEndpoint<LoginRequest>(accessor)
{
    protected new ILogger Logger = logger;

    public override void Configure(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/login", HandleAsync).WithName("Login").WithTags("Auth").AllowAnonymous();
    }



    protected override async Task<IResult> OnHandleAsync(LoginRequest request, CancellationToken ct)
    {
        AppDbContext dbContext = GetRequired<AppDbContext>();
        ITokenService tokenService = GetRequired<ITokenService>();

        Admin? admin = await dbContext
            .Admin.Where(a => a.Name == request.Name)
            .FirstOrDefaultAsync(cancellationToken: ct);

        if (admin is null || !BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash))
            return Results.Unauthorized();

        string? token = tokenService.GenerateToken(admin);
        return Results.Ok(new { Token = token });
    }
}
