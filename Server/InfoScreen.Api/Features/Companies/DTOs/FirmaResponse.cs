namespace InfoScreen.Api.Features.Companies.DTOs;

public record FirmaResponse(
    Guid Id,
    string Name,
    string Logo,
    string Floor,
    string Info,
    string Email,
    string Phone,
    string Map
);
