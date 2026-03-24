namespace RG15.Api.Features.Firmaer.DTOs;

public record FirmaRequest(
    string? Navn,
    string? Etasje,
    string? Info,
    string? Epost,
    string? Telefon,
    IFormFile? Logo,
    IFormFile? Kart
);
