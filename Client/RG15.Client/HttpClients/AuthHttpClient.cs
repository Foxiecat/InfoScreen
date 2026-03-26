using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using RG15.Client.Models;

namespace RG15.Client.HttpClients;

public class AuthHttpClient(HttpClient httpClient, ProtectedLocalStorage localStorage)
{
    private readonly ProtectedLocalStorage _localStorage = localStorage;
    public async Task<string?> LoginAsync(string name, string password)
    {
        var request = new { Name = name, Password = password };
        HttpResponseMessage result = await httpClient.PostAsJsonAsync($"auth/login", request);
        if (!result.IsSuccessStatusCode)
            return null;

        AuthResponse? response = await result.Content.ReadFromJsonAsync<AuthResponse>();
        return response?.Token;
    }

    public async Task<bool> RegisterAsync(string name, string password)
    {
        var token = await _localStorage.GetAsync<string>("authToken");

        if (!token.Success || string.IsNullOrEmpty(token.Value))
        {
            Console.WriteLine("No token found in storage!");
            return false;
        }

        var request = new { Name = name, Password = password };

        httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.Value);
        HttpResponseMessage result = await httpClient.PostAsJsonAsync($"auth/register", request);
        return result.IsSuccessStatusCode;
    }
}