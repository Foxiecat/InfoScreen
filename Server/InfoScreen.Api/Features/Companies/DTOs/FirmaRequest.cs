using System.ComponentModel.DataAnnotations;

namespace InfoScreen.Api.Features.Companies.DTOs;

public record FirmaRequest
{
    [Required(ErrorMessage = "Firma navn er påkrevd!")]
    public string Name    { get; init; }

    [Required(ErrorMessage = "Etasje er påkrevd!")]
    public string Floor  { get; init; }

    [Required(ErrorMessage = "Info er påkrevd!")]
    public string Info    { get; init; }

    [Required(ErrorMessage = "E-postadresse er påkrevd!"),
     EmailAddress( ErrorMessage = "Ugyldig E-postadresse")]
    public string Email   { get; init; }

    [Required(ErrorMessage = "Telefonnummer er påkrevd!"),
     Phone( ErrorMessage = "Ugyldig telefonnummer")]
    public string Phone { get; init; }

    [Required(ErrorMessage = "Logo er påkrevd!")]
    public string Logo    { get; init; }

    [Required(ErrorMessage = "Kart er påkrevd!")]
    public string Map    { get; init; }
}