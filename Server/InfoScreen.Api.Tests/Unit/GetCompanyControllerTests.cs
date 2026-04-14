using Microsoft.AspNetCore.Mvc;
using InfoScreen.Api.Features.Companies;
using InfoScreen.Api.Features.Companies.Controllers;
using InfoScreen.Api.Features.Companies.DTOs;
using Microsoft.Extensions.Logging.Abstractions;

namespace InfoScreen.Api.Tests.Unit;

public class GetCompanyControllerTests
{
    [Fact]
    public async Task GetByIdAsync_ReturnsOk_WhenCompanyExists()
    {
        using var dbContext = TestDbContextFactory.Create();
        Company company = CreateCompany(Guid.NewGuid(), "Alpha Industries");
        dbContext.Company.Add(company);
        await dbContext.SaveChangesAsync();
        GetCompanyController sut = new(dbContext, new CompanyMapper(), NullLogger<GetCompanyController>.Instance);

        IActionResult result = await sut.GetByIdAsync(company.Id);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
        Company response = Assert.IsType<Company>(ok.Value);
        Assert.Equal(company.Id, response.Id);
        Assert.Equal("Alpha Industries", response.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNotFound_WhenCompanyDoesNotExist()
    {
        using var dbContext = TestDbContextFactory.Create();
        GetCompanyController sut = new(dbContext, new CompanyMapper(), NullLogger<GetCompanyController>.Instance);
        Guid missingId = Guid.NewGuid();

        IActionResult result = await sut.GetByIdAsync(missingId);

        NotFoundObjectResult notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal("Firmaet du leter etter finnes ikke.", notFound.Value);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyResponseList_WhenNoCompaniesExist()
    {
        using var dbContext = TestDbContextFactory.Create();
        GetCompanyController sut = new(dbContext, new CompanyMapper(), NullLogger<GetCompanyController>.Instance);

        IActionResult result = await sut.GetAllAsync();

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
        List<FirmaResponse> response = Assert.IsType<List<FirmaResponse>>(ok.Value);
        Assert.Empty(response);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsCompaniesSortedByName_WhenCompaniesExist()
    {
        using var dbContext = TestDbContextFactory.Create();
        dbContext.Company.AddRange(
            CreateCompany(Guid.NewGuid(), "Zeta Services"),
            CreateCompany(Guid.NewGuid(), "Beta Consulting"),
            CreateCompany(Guid.NewGuid(), "Alpha Industries"));
        await dbContext.SaveChangesAsync();
        GetCompanyController sut = new(dbContext, new CompanyMapper(), NullLogger<GetCompanyController>.Instance);

        IActionResult result = await sut.GetAllAsync();

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
        IEnumerable<FirmaResponse> response = Assert.IsAssignableFrom<IEnumerable<FirmaResponse>>(ok.Value);
        Assert.Equal(
            ["Alpha Industries", "Beta Consulting", "Zeta Services"],
            response.Select(company => company.Name).ToList());
    }

    private static Company CreateCompany(Guid id, string name) => new()
    {
        Id = id,
        Name = name,
        Floor = "2 etg",
        Info = "Office info",
        Email = "post@example.com",
        Phone = "12345678",
        Logo = "images/logos/sample.png",
        Map = "images/maps/sample.png"
    };
}
