using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components.Forms;

namespace InfoScreen.Client.Models;

public class CompanyRequest
{
    [Required(ErrorMessage = "Firma navn er påkrevd!")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Etasje er påkrevd!")]
    public string? Floor { get; set; }

    [Required(ErrorMessage = "Info om hvor firmaet er i byggningen er påkrevd!")]
    public string? Info { get; set; }

    [Required(ErrorMessage = "E-post er påkrevd!")]
    [EmailAddress(ErrorMessage = "Ugyldig E-postadresse")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Telefon nummer er påkrevd!")]
    [Phone]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Logo er påkrevd!")]
    public string? Logo { get; set; }

    [Required(ErrorMessage = "Kart bilde er påkrevd!")]
    public string? Map { get; set; }
}