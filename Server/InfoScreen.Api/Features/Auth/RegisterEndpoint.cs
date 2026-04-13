using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Shared;

namespace InfoScreen.Api.Features.Auth;

public record RegisterRequest(string Name, string Password);

public partial class RegisterEndpoint(IHttpContextAccessor accessor, ILogger<RegisterEndpoint> logger)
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
        bool hasAnyAdmins = await dbContext.Admin.AnyAsync(cancellationToken: ct);
        bool isAuthenticated = HttpContext.User.Identity?.IsAuthenticated == true;
        if (hasAnyAdmins && !isAuthenticated)
        {
            LogRegistrationRejectedForAnonymousUser(Logger);
            return Results.Unauthorized();
        }

        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Results.BadRequest("Name and password are required.");
        }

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

        LogAdminRegistered(Logger, request.Name);
        return Results.Ok("Admin registered successfully.");
    }

    [LoggerMessage(LogLevel.Warning, "Registration rejected for anonymous user because admin account already exists.")]
    private static partial void LogRegistrationRejectedForAnonymousUser(ILogger logger);

    [LoggerMessage(LogLevel.Information, "Admin account registered: {AdminName}")]
    private static partial void LogAdminRegistered(ILogger logger, string adminName);
}
