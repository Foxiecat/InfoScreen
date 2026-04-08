using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RG15.Client.HttpClients;
using RG15.Client.Tests.TestDoubles;

namespace RG15.Client.Tests.HttpClients;

public class AuthHttpClientTests
{
    [Fact]
    public async Task LoginAsync_ReturnsToken_WhenApiReturnsSuccess()
    {
        HttpRequestMessage? capturedRequest = null;
        string? requestBody = null;

        FakeHttpMessageHandler handler = new(async (request, _) =>
        {
            capturedRequest = request;
            requestBody = await request.Content!.ReadAsStringAsync();

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create(new { token = "jwt-token" })
            };
        });

        HttpClient httpClient = new(handler) { BaseAddress = new Uri("https://rg15.test/") };
        AuthHttpClient sut = new(httpClient, null!);

        var token = await sut.LoginAsync("admin", "secret");

        Assert.Equal("jwt-token", token);
        Assert.NotNull(capturedRequest);
        Assert.Equal(HttpMethod.Post, capturedRequest!.Method);
        Assert.Equal("https://rg15.test/auth/login", capturedRequest.RequestUri!.ToString());

        using JsonDocument body = JsonDocument.Parse(requestBody!);
        Assert.Equal("admin", body.RootElement.GetProperty("name").GetString());
        Assert.Equal("secret", body.RootElement.GetProperty("password").GetString());
    }

    [Fact]
    public async Task LoginAsync_ReturnsNull_WhenApiReturnsFailure()
    {
        FakeHttpMessageHandler handler = new((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)));

        HttpClient httpClient = new(handler) { BaseAddress = new Uri("https://rg15.test/") };
        AuthHttpClient sut = new(httpClient, null!);

        var token = await sut.LoginAsync("admin", "bad-password");

        Assert.Null(token);
    }
}
