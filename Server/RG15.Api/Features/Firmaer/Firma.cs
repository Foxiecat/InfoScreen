namespace RG15.Api.Features.Firmaer;

public class Firma
{
    public Guid Id { get; set; }
    public byte[] LogoData { get; set; } = [];
    public string LogoType { get; set; } = "";
    public string LogoName { get; set; } = "";
    public string? Navn { get; set; }
    public string? Etasje { get; set; }
    public string? Info { get; set; }
    public string? Epost { get; set; }
    public string? Telefon { get; set; }
    public byte[] KartData { get; set; } = [];
    public string KartType { get; set; } = "";
    public string KartName { get; set; } = "";
}
