using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using RG15.Client.Models;

namespace RG15.Client.HttpClients;

public class FirmaHttpClient(HttpClient httpClient, ProtectedLocalStorage localStorage)
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly ProtectedLocalStorage _localStorage = localStorage;

    private string BaseUrl => "http://localhost:5051/";

    public async Task<HttpResponseMessage> CreateFirmaAsync(MultipartFormDataContent request)
    {
        var token = await _localStorage.GetAsync<string>("authToken");

        if (!token.Success || string.IsNullOrEmpty(token.Value))
        {
            Console.WriteLine("No token found in storage!");
            return null;
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);

        var result = await _httpClient.PostAsync("api/Firma", request);
        return result;
    }

    public async Task<List<Firma>> GetFirmaAsync()
    {
        List<Firma>? firmaer = await _httpClient.GetFromJsonAsync<List<Firma>>($"api/Firma");

        return firmaer?.Select(request => new Firma
        {
            Id = request.Id,
            Navn = request.Navn,
            Logo = $"{BaseUrl}api/Firma/{request.Id}/logo",
            Etasje = request.Etasje,
            Info = request.Info,
            Epost = request.Epost,
            Telefon = request.Telefon,
            Kart = $"{BaseUrl}api/Firma/{request.Id}/kart",
        }).ToList() ?? [];
    }

    public async Task<Firma> GetFirmaByIdAsync(Guid id)
    {
        Firma request = await _httpClient.GetFromJsonAsync<Firma>($"api/Firma/{id}");

        if (request == null) return null;

        return new Firma
        {
            Id = request.Id,
            Navn = request.Navn,
            Logo = $"{BaseUrl}/api/Firma/{request.Id}/logo",
            Etasje = request.Etasje,
            Info = request.Info,
            Epost = request.Epost,
            Telefon = request.Telefon,
            Kart = $"{BaseUrl}/api/Firma/{request.Id}/kart",
        };
    }

    public async Task<HttpResponseMessage> UpdateFirmaAsync(Guid id, MultipartFormDataContent request)
    {
        var token = await _localStorage.GetAsync<string>("authToken");

        if (!token.Success || string.IsNullOrEmpty(token.Value))
        {
            Console.WriteLine("No token found in storage!");
            return null;
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);

        var result = await _httpClient.PutAsync($"api/Firma/{id}", request);
        return result;
    }

    public async Task<HttpResponseMessage> DeleteFirmaAsync(Guid id)
    {
        var token = await _localStorage.GetAsync<string>("authToken");

        if (!token.Success || string.IsNullOrEmpty(token.Value))
        {
            Console.WriteLine("No token found in storage!");
            return null;
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);

        HttpResponseMessage result = await _httpClient.DeleteAsync($"api/Firma/{id}");
        return result;
    }
}