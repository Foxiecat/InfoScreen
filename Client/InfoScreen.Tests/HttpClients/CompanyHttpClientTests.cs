using System.Net;
using System.Net.Http.Json;
using InfoScreen.HttpClients;
using InfoScreen.Models;
using InfoScreen.Tests.TestDoubles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;

namespace InfoScreen.Tests.HttpClients;

public class CompanyHttpClientTests
{
    [Fact]
    public async Task GetCompaniesAsync_ReturnsCompanies_WhenApiReturnsSuccess()
    {
        HttpRequestMessage? capturedRequest = null;
        List<Company> companies = [CreateCompany("Alpha"), CreateCompany("Beta")];
        FakeHttpMessageHandler handler = new(
            (request, _) =>
            {
                capturedRequest = request;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(companies)
                });
            });

        HttpClient httpClient = new(handler);
        CompanyHttpClient sut = new(httpClient, null!, NullLogger<CompanyHttpClient>.Instance, CreateConfigurationWithBaseUrl());

        List<Company> result = await sut.GetCompaniesAsync();

        Assert.Equal(2, result.Count);
        Assert.Equal(["Alpha", "Beta"], result.Select(company => company.Name).ToList());
        Assert.NotNull(capturedRequest);
        Assert.Equal("https://api.rg15.test/api/Company", capturedRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetCompaniesAsync_ReturnsEmptyList_WhenApiReturnsNullPayload()
    {
        FakeHttpMessageHandler handler = new(
            (_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = JsonContent.Create((List<Company>?)null)
            }));

        HttpClient httpClient = new(handler);
        CompanyHttpClient sut = new(httpClient, null!, NullLogger<CompanyHttpClient>.Instance, CreateConfigurationWithBaseUrl());

        List<Company> result = await sut.GetCompaniesAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCompaniesAsync_ReturnsEmptyList_WhenHttpRequestFails()
    {
        FakeHttpMessageHandler handler = new((_, _) => throw new HttpRequestException("network error"));
        HttpClient httpClient = new(handler);
        CompanyHttpClient sut = new(httpClient, null!, NullLogger<CompanyHttpClient>.Instance, CreateConfigurationWithBaseUrl());

        List<Company> result = await sut.GetCompaniesAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetCompanyByIdAsync_ReturnsCompany_WhenApiReturnsSuccess()
    {
        Guid companyId = Guid.NewGuid();
        HttpRequestMessage? capturedRequest = null;
        Company company = CreateCompany("Alpha");
        company.Id = companyId;

        FakeHttpMessageHandler handler = new(
            (request, _) =>
            {
                capturedRequest = request;
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(company)
                });
            });

        HttpClient httpClient = new(handler);
        CompanyHttpClient sut = new(httpClient, null!, NullLogger<CompanyHttpClient>.Instance, CreateConfigurationWithBaseUrl());

        Company? result = await sut.GetCompanyByIdAsync(companyId);

        Assert.NotNull(result);
        Assert.Equal(companyId, result!.Id);
        Assert.Equal("Alpha", result.Name);
        Assert.NotNull(capturedRequest);
        Assert.Equal($"https://api.rg15.test/api/Company/{companyId}", capturedRequest!.RequestUri!.ToString());
    }

    [Fact]
    public async Task GetCompanyByIdAsync_ReturnsNull_WhenHttpRequestFails()
    {
        FakeHttpMessageHandler handler = new((_, _) => throw new HttpRequestException("network error"));
        HttpClient httpClient = new(handler);
        CompanyHttpClient sut = new(httpClient, null!, NullLogger<CompanyHttpClient>.Instance, CreateConfigurationWithBaseUrl());

        Company? result = await sut.GetCompanyByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCompaniesAsync_ThrowsInvalidOperationException_WhenBaseUrlIsMissing()
    {
        FakeHttpMessageHandler handler = new((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));
        HttpClient httpClient = new(handler);
        IConfiguration configuration = new ConfigurationBuilder().Build();
        CompanyHttpClient sut = new(httpClient, null!, NullLogger<CompanyHttpClient>.Instance, configuration);

        InvalidOperationException exception = await Assert.ThrowsAsync<InvalidOperationException>(() => sut.GetCompaniesAsync());

        Assert.Equal("ApiBase is not configured", exception.Message);
    }

    private static IConfiguration CreateConfigurationWithBaseUrl() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ApiSettings:BaseUrl"] = "https://api.rg15.test"
            })
            .Build();

    private static Company CreateCompany(string name) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            Logo = "images/logos/logo.png",
            Email = "post@rg15.no",
            Phone = "12345678",
            Floor = "2",
            Info = "Company info",
            Map = "images/maps/map.png"
        };
}
