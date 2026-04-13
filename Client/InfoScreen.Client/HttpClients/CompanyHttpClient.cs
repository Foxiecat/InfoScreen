using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using InfoScreen.Client.Models;

namespace InfoScreen.Client.HttpClients;

public class CompanyHttpClient(
    HttpClient httpClient,
    ProtectedLocalStorage localStorage,
    ILogger<CompanyHttpClient> logger,
    IConfiguration configuration)
{
    private string BaseUrl => configuration["ApiSettings:BaseUrl"]
        ?? throw new InvalidOperationException("ApiBase is not configured");

    public async Task<List<Company>> GetCompaniesAsync()
    {
        try
        {
            List<Company>? companies = await httpClient.GetFromJsonAsync<List<Company>>($"{BaseUrl}/api/Company");
            return companies ?? [];
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Could not reach API when loading company list.");
            return [];
        }
    }

    public async Task<Company?> GetCompanyByIdAsync(Guid id)
    {
        try
        {
            return await httpClient.GetFromJsonAsync<Company>($"{BaseUrl}/api/Company/{id}");
        }
        catch (HttpRequestException ex)
        {
            logger.LogError(ex, "Could not reach API when loading company with id {CompanyId}.", id);
            return null;
        }
    }

    public async Task<HttpResponseMessage> CreateCompanyAsync(Company company)
    {
        await AttachTokenAsync();
        return await httpClient.PostAsJsonAsync($"{BaseUrl}/api/Company", company);
    }

    public async Task<HttpResponseMessage> UpdateCompanyAsync(Guid id, Company company)
    {
        await AttachTokenAsync();
        return await httpClient.PutAsJsonAsync($"{BaseUrl}/api/Company/{id}", company);
    }

    public async Task<HttpResponseMessage> DeleteCompanyAsync(Guid id)
    {
        await AttachTokenAsync();
        return await httpClient.DeleteAsync($"{BaseUrl}/api/Company/{id}");
    }

    private async Task AttachTokenAsync()
    {
        var token = await localStorage.GetAsync<string>("authToken");

        if (!token.Success || string.IsNullOrEmpty(token.Value))
        {
            logger.LogWarning("Attempted authorized request with no token in storage");
            throw new UnauthorizedAccessException("No auth token found. Please log in again.");
        }

        httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.Value);
    }

    private static MultipartFormDataContent BuildFormContent(Company company)
    {
        MultipartFormDataContent content = new();
        content.Add(new StringContent(company.Name),  nameof(company.Name));
        content.Add(new StringContent(company.Email), nameof(company.Email));
        content.Add(new StringContent(company.Phone), nameof(company.Phone));
        content.Add(new StringContent(company.Floor), nameof(company.Floor));
        content.Add(new StringContent(company.Info),  nameof(company.Info));
        content.Add(new StringContent(company.Logo),  nameof(company.Logo));
        content.Add(new StringContent(company.Map),   nameof(company.Map));
        return content;
    }
}
