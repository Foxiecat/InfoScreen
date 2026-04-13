namespace InfoScreen.Api.Features.Companies.DTOs;

public record CompanyUpdateRequest
{
    public string? Navn    { get; init; }
    public string? Etasje  { get; init; }
    public string? Info    { get; init; }
    public string? Epost   { get; init; }
    public string? Telefon { get; init; }
    public string? Logo    { get; init; }
    public string? Map    { get; init; }
}