using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using InfoScreen.Api.Features.Companies;
using InfoScreen.Api.Features.Companies.Controllers;
using System.Security.Claims;

namespace InfoScreen.Api.Tests.Unit;

public class DeleteFirmaControllerTests
{
    [Fact]
    public async Task DeleteByIdAsync_ReturnsNotFound_WhenCompanyDoesNotExist()
    {
        using var dbContext = TestDbContextFactory.Create();
        DeleteFirmaController sut = new(dbContext, NullLogger<DeleteFirmaController>.Instance);
        Guid missingId = Guid.NewGuid();

        IActionResult result = await sut.DeleteByIdAsync(missingId);

        NotFoundObjectResult notFound = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equal($"Firma with ID {missingId} was not found", notFound.Value);
    }

    [Fact]
    public async Task DeleteByIdAsync_RemovesCompanyAndReturnsOk_WhenCompanyExists()
    {
        using var dbContext = TestDbContextFactory.Create();
        Company company = CreateCompany(Guid.NewGuid(), "Delete Me");
        dbContext.Company.Add(company);
        await dbContext.SaveChangesAsync();
        DeleteFirmaController sut = new(dbContext, NullLogger<DeleteFirmaController>.Instance);
        SetUserContext(sut);

        IActionResult result = await sut.DeleteByIdAsync(company.Id);

        Assert.IsType<OkResult>(result);
        bool exists = await dbContext.Company.AnyAsync(entity => entity.Id == company.Id);
        Assert.False(exists);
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
