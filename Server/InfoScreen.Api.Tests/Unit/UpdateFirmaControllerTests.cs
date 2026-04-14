using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using InfoScreen.Api.Features.Companies;
using InfoScreen.Api.Features.Companies.Controllers;
using InfoScreen.Api.Features.Companies.DTOs;
using System.Security.Claims;

namespace InfoScreen.Api.Tests.Unit;

public class UpdateFirmaControllerTests
{
    [Fact]
    public async Task UpdateAsync_ReturnsNotFound_WhenCompanyDoesNotExist()
    {
        using var dbContext = TestDbContextFactory.Create();
        UpdateFirmaController sut = new(dbContext, new CompanyMapper(), NullLogger<UpdateFirmaController>.Instance);
        Guid missingId = Guid.NewGuid();

        IActionResult result = await sut.UpdateAsync(missingId, CreateRequest(name: "Updated Company"));

        NotFoundObjectResult notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal($"Firma with ID {missingId} was not found", notFound.Value);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesOnlyProvidedFields_AndReturnsUpdatedCompany()
    {
        using var dbContext = TestDbContextFactory.Create();
        Company existingCompany = CreateCompany(Guid.NewGuid(), "Original Name");
        dbContext.Company.Add(existingCompany);
        await dbContext.SaveChangesAsync();
        UpdateFirmaController sut = new(dbContext, new CompanyMapper(), NullLogger<UpdateFirmaController>.Instance);
        SetUserContext(sut);

        FirmaRequest request = CreateRequest(
            name: "Updated Name",
            floor: "   ",
            info: "Updated info",
            email: "",
            phone: "11223344",
            logo: "images/logos/updated.png",
            map: "images/maps/updated.png");

        IActionResult result = await sut.UpdateAsync(existingCompany.Id, request);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
        FirmaResponse response = Assert.IsType<FirmaResponse>(ok.Value);

        Assert.Equal("Updated Name", response.Name);
        Assert.Equal("2 etg", response.Floor);
        Assert.Equal("Updated info", response.Info);
        Assert.Equal("post@example.com", response.Email);
        Assert.Equal("11223344", response.Phone);
        Assert.Equal("images/logos/updated.png", response.Logo);
        Assert.Equal("images/maps/updated.png", response.Map);

        Company? persisted = await dbContext.Company.FindAsync(existingCompany.Id);
        Assert.NotNull(persisted);
        Assert.Equal("Updated Name", persisted!.Name);
        Assert.Equal("2 etg", persisted.Floor);
        Assert.Equal("Updated info", persisted.Info);
        Assert.Equal("post@example.com", persisted.Email);
        Assert.Equal("11223344", persisted.Phone);
        Assert.Equal("images/logos/updated.png", persisted.Logo);
        Assert.Equal("images/maps/updated.png", persisted.Map);
    }

    [Fact]
    public async Task UpdateAsync_DoesNotOverwriteLogoAndMap_WhenRequestValuesAreNull()
    {
        using var dbContext = TestDbContextFactory.Create();
        Company existingCompany = CreateCompany(Guid.NewGuid(), "Original Name");
        dbContext.Company.Add(existingCompany);
        await dbContext.SaveChangesAsync();
        UpdateFirmaController sut = new(dbContext, new CompanyMapper(), NullLogger<UpdateFirmaController>.Instance);
        SetUserContext(sut);

        FirmaRequest request = CreateRequest(
            name: existingCompany.Name,
            floor: existingCompany.Floor,
            info: existingCompany.Info,
            email: existingCompany.Email,
            phone: existingCompany.Phone,
            logo: null!,
            map: null!);

        IActionResult result = await sut.UpdateAsync(existingCompany.Id, request);

        OkObjectResult ok = Assert.IsType<OkObjectResult>(result);
        FirmaResponse response = Assert.IsType<FirmaResponse>(ok.Value);
        Assert.Equal("images/logos/sample.png", response.Logo);
        Assert.Equal("images/maps/sample.png", response.Map);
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

    private static FirmaRequest CreateRequest(
        string name,
        string floor = "3 etg",
        string info = "Reception and customer desk",
        string email = "post@example.com",
        string phone = "12345678",
        string logo = "images/logos/sample.png",
        string map = "images/maps/sample.png"
    ) => new()
    {
        Name = name,
        Floor = floor,
        Info = info,
        Email = email,
        Phone = phone,
        Logo = logo,
        Map = map
    };

    private static void SetUserContext(ControllerBase controller)
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(
                    new ClaimsIdentity(
                        [new Claim(ClaimTypes.Name, "unit-test-admin")],
                        "TestAuth"))
            }
        };
    }
}
