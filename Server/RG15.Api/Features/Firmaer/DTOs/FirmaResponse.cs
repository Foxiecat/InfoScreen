namespace RG15.Api.Features.Firmaer.DTOs;

public record FirmaResponse(
    Guid Id,
    string Navn,
    string Etasje,
    string Info,
    string Epost,
    string Telefon,
    byte[] LogoData,
    string LogoName,
    string LogoType,
    byte[] KartData,
    string KartName,
    string KartType
);
