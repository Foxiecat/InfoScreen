using Microsoft.AspNetCore.Components.Forms;

namespace InfoScreen.Client.Models;

public class UpdateFirma
{
    public string Navn { get; set; } = "";
    public string Epost { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Etasje { get; set; } = "";
    public string Info { get; set; } = "";
    public IBrowserFile? Logo { get; set; }
    public IBrowserFile? Kart { get; set; }
}
