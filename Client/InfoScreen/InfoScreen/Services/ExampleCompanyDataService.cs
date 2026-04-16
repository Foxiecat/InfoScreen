using System.Text.Json;
using InfoScreen.Models;

namespace InfoScreen.Services;

public class ExampleCompanyDataService(
    IWebHostEnvironment environment,
    ILogger<ExampleCompanyDataService> logger)
{
    private const string DefaultExampleLogo = "gfx/placeholders/company-logo.svg";
    private const string DefaultExampleMap = "gfx/placeholders/company-map.svg";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<List<Company>> LoadCompaniesAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        string normalizedPath = NormalizePath(relativePath);
        if (string.IsNullOrEmpty(normalizedPath))
        {
            return [];
        }

        string fullPath = Path.Combine(environment.WebRootPath, normalizedPath.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(fullPath))
        {
            logger.LogWarning("Example companies file not found at '{Path}'.", fullPath);
            return [];
        }

        try
        {
            await using FileStream stream = File.OpenRead(fullPath);
            List<Company>? companies = await JsonSerializer.DeserializeAsync<List<Company>>(stream, JsonOptions, cancellationToken);
            if (companies is null)
            {
                return [];
            }

            return [.. companies.Select(NormalizeCompany)];
        }
        catch (JsonException exception)
        {
            logger.LogError(exception, "Failed to parse example companies JSON from '{Path}'.", fullPath);
            return [];
        }
        catch (IOException exception)
        {
            logger.LogError(exception, "Failed to read example companies JSON from '{Path}'.", fullPath);
            return [];
        }
    }

    private static string NormalizePath(string relativePath)
    {
        string normalized = relativePath.Trim().TrimStart('/').Replace('\\', '/');
        if (string.IsNullOrWhiteSpace(normalized) || normalized.Contains("..", StringComparison.Ordinal))
        {
            return string.Empty;
        }

        return normalized;
    }

    private static Company NormalizeCompany(Company company)
    {
        string logo = string.IsNullOrWhiteSpace(company.Logo)
            ? DefaultExampleLogo
            : company.Logo;
        string map = string.IsNullOrWhiteSpace(company.Map)
            ? DefaultExampleMap
            : company.Map;

        return new Company
        {
            Id = company.Id == Guid.Empty ? Guid.NewGuid() : company.Id,
            Name = company.Name ?? string.Empty,
            Logo = logo,
            Email = company.Email ?? string.Empty,
            Phone = company.Phone ?? string.Empty,
            Floor = company.Floor ?? string.Empty,
            Info = company.Info ?? string.Empty,
            Map = map
        };
    }
}
