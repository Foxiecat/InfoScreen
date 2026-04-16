using InfoScreen.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;

namespace InfoScreen.Tests.Services;

public class ExampleCompanyDataServiceTests
{
    [Fact]
    public async Task LoadCompaniesAsync_ReturnsCompanies_WhenJsonFileExists()
    {
        string webRoot = CreateTempDirectory();
        try
        {
            Directory.CreateDirectory(Path.Combine(webRoot, "data"));
            await File.WriteAllTextAsync(
                Path.Combine(webRoot, "data", "example-companies.json"),
                """
                [
                  {
                    "id": "11111111-1111-1111-1111-111111111111",
                    "name": "Studio 945",
                    "logo": "images/logos/a.png",
                    "email": "studio945@example.local",
                    "phone": "40000001",
                    "floor": "1",
                    "info": "Sample",
                    "map": "images/maps/a.png"
                  }
                ]
                """
            );

            ExampleCompanyDataService sut = new(
                new StubWebHostEnvironment(webRoot),
                NullLogger<ExampleCompanyDataService>.Instance);

            var companies = await sut.LoadCompaniesAsync("/data/example-companies.json");

            Assert.Single(companies);
            Assert.Equal("Studio 945", companies[0].Name);
            Assert.Equal("images/logos/a.png", companies[0].Logo);
        }
        finally
        {
            DeleteDirectoryIfExists(webRoot);
        }
    }

    [Fact]
    public async Task LoadCompaniesAsync_ReturnsEmptyList_WhenPathIsInvalid()
    {
        ExampleCompanyDataService sut = new(
            new StubWebHostEnvironment(Path.GetTempPath()),
            NullLogger<ExampleCompanyDataService>.Instance);

        var companies = await sut.LoadCompaniesAsync("../example-companies.json");

        Assert.Empty(companies);
    }

    [Fact]
    public async Task LoadCompaniesAsync_ReturnsEmptyList_WhenFileDoesNotExist()
    {
        ExampleCompanyDataService sut = new(
            new StubWebHostEnvironment(Path.GetTempPath()),
            NullLogger<ExampleCompanyDataService>.Instance);

        var companies = await sut.LoadCompaniesAsync("/data/missing.json");

        Assert.Empty(companies);
    }

    [Fact]
    public async Task LoadCompaniesAsync_UsesDefaultPlaceholderMedia_WhenLogoAndMapAreMissing()
    {
        string webRoot = CreateTempDirectory();
        try
        {
            Directory.CreateDirectory(Path.Combine(webRoot, "data"));
            await File.WriteAllTextAsync(
                Path.Combine(webRoot, "data", "example-companies.json"),
                """
                [
                  {
                    "id": "22222222-2222-2222-2222-222222222222",
                    "name": "Studio 773",
                    "logo": "",
                    "email": "studio773@example.local",
                    "phone": "40000002",
                    "floor": "2",
                    "info": "Sample",
                    "map": ""
                  }
                ]
                """
            );

            ExampleCompanyDataService sut = new(
                new StubWebHostEnvironment(webRoot),
                NullLogger<ExampleCompanyDataService>.Instance);

            var companies = await sut.LoadCompaniesAsync("/data/example-companies.json");

            Assert.Single(companies);
            Assert.Equal("gfx/placeholders/company-logo.svg", companies[0].Logo);
            Assert.Equal("gfx/placeholders/company-map.svg", companies[0].Map);
        }
        finally
        {
            DeleteDirectoryIfExists(webRoot);
        }
    }

    private static string CreateTempDirectory()
    {
        string path = Path.Combine(Path.GetTempPath(), "infoscreen-client-tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }

    private static void DeleteDirectoryIfExists(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }

    private sealed class StubWebHostEnvironment(string webRootPath) : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = "InfoScreen.Tests";
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = webRootPath;
        public string EnvironmentName { get; set; } = "Development";
        public string ContentRootPath { get; set; } = webRootPath;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
