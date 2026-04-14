using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using InfoScreen.Api.Features.Companies;
using InfoScreen.Api.Features.Companies.Controllers;
using InfoScreen.Api.Features.Companies.DTOs;
using InfoScreen.Api.Features.Companies.Interfaces;
using System.Security.Claims;

namespace InfoScreen.Api.Tests.Unit;

public class CreateCompanyControllerTests
{
    [Fact]
    public async Task AddAsync_ReturnsCreatedAtRoute_WhenCompanyDoesNotExist()
    {
        using var dbContext = TestDbContextFactory.Create();
        Guid newCompanyId = Guid.NewGuid();
        Company mappedEntity = CreateCompany(newCompanyId, "Acme Services");
        ICompanyMapper mapper = new StubCompanyMapper(
            _ => mappedEntity,
            entity => ToResponse(entity));
        CreateCompanyController sut = new(dbContext, mapper, NullLogger<CreateCompanyController>.Instance);
        SetUserContext(sut);

        IActionResult result = await sut.AddAsync(CreateRequest("Acme Services"));

        CreatedAtRouteResult created = Assert.IsType<CreatedAtRouteResult>(result);
        Assert.Equal("GetCompanyByIdAsync", created.RouteName);
        Assert.NotNull(created.RouteValues);
        Assert.Equal(newCompanyId, created.RouteValues!["id"]);

        FirmaResponse response = Assert.IsType<FirmaResponse>(created.Value);
        Assert.Equal(newCompanyId, response.Id);
        Assert.Equal("Acme Services", response.Name);

        bool exists = await dbContext.Company.AnyAsync(company => company.Id == newCompanyId);
        Assert.True(exists);
    }

    [Fact]
    public async Task AddAsync_ReturnsBadRequest_WhenCompanyWithSameIdAlreadyExists()
    {
        using var dbContext = TestDbContextFactory.Create();
        Guid companyId = Guid.NewGuid();

        dbContext.Company.Add(CreateCompany(companyId, "Existing Company"));
        await dbContext.SaveChangesAsync();

        Company mappedEntity = CreateCompany(companyId, "Duplicate Company");
        ICompanyMapper mapper = new StubCompanyMapper(
            _ => mappedEntity,
            entity => ToResponse(entity));
        CreateCompanyController sut = new(dbContext, mapper, NullLogger<CreateCompanyController>.Instance);

        IActionResult result = await sut.AddAsync(CreateRequest("Duplicate Company"));

        BadRequestObjectResult badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Oops! Firma: Duplicate Company finnes allerede.", badRequest.Value);

        int companyCount = await dbContext.Company.CountAsync();
        Assert.Equal(1, companyCount);
    }

    private static FirmaRequest CreateRequest(string name) => new()
    {
        Name = name,
        Floor = "3 etg",
        Info = "Reception and customer desk",
        Email = "post@example.com",
        Phone = "12345678",
        Logo = "images/logos/sample.png",
        Map = "images/maps/sample.png"
    };

    private static Company CreateCompany(Guid id, string name) => new()
    {
        Id = id,
        Name = name,
        Floor = "3 etg",
        Info = "Reception and customer desk",
        Email = "post@example.com",
        Phone = "12345678",
        Logo = "images/logos/sample.png",
        Map = "images/maps/sample.png"
    };

    private static FirmaResponse ToResponse(Company entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.Logo,
            entity.Floor,
            entity.Info,
            entity.Email,
            entity.Phone,
            entity.Map);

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

    private sealed class StubCompanyMapper(
        Func<FirmaRequest, Company> toEntity,
        Func<Company, FirmaResponse> toResponse
    ) : ICompanyMapper
    {
        public Company ToEntity(FirmaRequest request) => toEntity(request);

        public FirmaResponse ToResponse(Company entity) => toResponse(entity);
    }
}
