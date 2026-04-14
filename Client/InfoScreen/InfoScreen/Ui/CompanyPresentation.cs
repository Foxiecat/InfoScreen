using InfoScreen.Models;

namespace InfoScreen.Ui;

public static class CompanyPresentation
{
    public static string GetName(Company company, bool anonymize)
        => anonymize ? $"Studio {GetStableCode(company.Id)}" : company.Name;

    public static string GetEmail(Company company, bool anonymize)
        => anonymize ? "hidden@private.local" : company.Email;

    public static string GetPhone(Company company, bool anonymize)
        => anonymize ? "XX XX XX XX" : company.Phone;

    public static string GetFloor(Company company, bool anonymize)
        => anonymize ? "Skjult" : company.Floor;

    public static string GetInfo(Company company, bool anonymize)
        => anonymize ? "Detaljer er skjult i anonym modus." : company.Info;

    public static string GetLogoPath(Company company, bool anonymize)
    {
        if (anonymize)
        {
            return "/images/placeholders/company-logo.svg";
        }

        return ToAbsolutePath(company.Logo, "/images/placeholders/company-logo.svg");
    }

    public static string GetMapPath(Company company, bool anonymize)
    {
        if (anonymize)
        {
            return "/images/placeholders/company-map.svg";
        }

        return ToAbsolutePath(company.Map, "/images/placeholders/company-map.svg");
    }

    public static string GetSearchText(Company company, bool anonymize)
        => GetName(company, anonymize);

    private static int GetStableCode(Guid id)
    {
        Span<byte> bytes = stackalloc byte[16];
        id.TryWriteBytes(bytes);

        uint hash = 2166136261;
        foreach (byte b in bytes)
        {
            hash ^= b;
            hash *= 16777619;
        }

        return (int)(hash % 900u) + 100;
    }

    private static string ToAbsolutePath(string? path, string fallback)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return fallback;
        }

        return $"/{path.TrimStart('/')}";
    }
}
