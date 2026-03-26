using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;

namespace RG15.Client.Models;

public class FirmaRequest
{
    [Required(ErrorMessage = "Firma navn er påkrevd!")]
    public string? Navn { get; set; }

    [Required(ErrorMessage = "Etasje er påkrevd!")]
    public string? Etasje { get; set; }

    [Required(ErrorMessage = "Info om hvor firmaet er i byggningen er påkrevd!")]
    public string? Info { get; set; }

    [Required(ErrorMessage = "E-post er påkrevd!")]
    [EmailAddress(ErrorMessage = "Ugyldig E-postadresse")]
    public string? Epost { get; set; }

    [Required(ErrorMessage = "Telefon nummer er påkrevd!")]
    [Phone]
    public string? Telefon { get; set; }

    [Required(ErrorMessage = "Logo er påkrevd!")]
    public IBrowserFile? Logo { get; set; }

    [Required(ErrorMessage = "Kart bilde er påkrevd!")]
    public IBrowserFile? Kart { get; set; }
}