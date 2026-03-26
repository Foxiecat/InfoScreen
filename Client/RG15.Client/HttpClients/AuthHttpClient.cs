using System.Text.Json;
using RG15.Client.Models;

namespace RG15.Client.HttpClients;

public class AuthHttpClient(HttpClient httpClient)
{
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
        var request = new { Name = name, Password = password };
        HttpResponseMessage result = await httpClient.PostAsJsonAsync($"auth/register", request);
        return result.IsSuccessStatusCode;
    }
}