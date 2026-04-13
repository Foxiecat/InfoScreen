namespace InfoScreen.Api.Features.Auth;

public class Admin
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string PasswordHash { get; set; }
}
