using Microsoft.EntityFrameworkCore;
using RG15.Api.Database;
using RG15.Api.Features.Shared;

namespace RG15.Api.Features.Auth;

public record RegisterRequest(string Name, string Password);

public class RegisterEndpoint(IHttpContextAccessor accessor, ILogger<RegisterEndpoint> logger)
    : BaseEndpoint<RegisterRequest>(accessor)
{
    protected new ILogger Logger = logger;

    public override void Configure(IEndpointRouteBuilder app)
    {
        app.MapPost("auth/register", HandleAsync).WithName("Register").WithTags("Auth").AllowAnonymous();
    }

    protected override async Task<IResult> OnHandleAsync(RegisterRequest request, CancellationToken ct)
    {
        AppDbContext dbContext = GetRequired<AppDbContext>();

        bool exists = await dbContext.Admin.AnyAsync(a => a.Name == request.Name, cancellationToken: ct);
        if (exists)
        {
            return Results.BadRequest("Admin with this name already exists.");
        }

        var admin = new Admin
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        dbContext.Admin.Add(admin);
        await dbContext.SaveChangesAsync(ct);

        return Results.Ok("Admin registered successfully.");
    }
}
