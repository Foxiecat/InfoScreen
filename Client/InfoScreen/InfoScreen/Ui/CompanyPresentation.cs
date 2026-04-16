using InfoScreen.Models;

namespace InfoScreen.Ui;

public static class CompanyPresentation
{
    public static string GetName(Company company)
        => company.Name;

    public static string GetEmail(Company company)
        => company.Email;

    public static string GetPhone(Company company)
        => company.Phone;

    public static string GetFloor(Company company)
        => company.Floor;

    public static string GetInfo(Company company)
        => company.Info;

    public static string GetLogoPath(Company company)
        => ToAbsolutePath(company.Logo, "/gfx/placeholders/company-logo.svg");

    public static string GetMapPath(Company company)
        => ToAbsolutePath(company.Map, "/gfx/placeholders/company-map.svg");

    public static string GetSearchText(Company company)
        => GetName(company);

    private static string ToAbsolutePath(string? path, string fallback)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return fallback;
        }

        return $"/{path.TrimStart('/')}";
    }
}
