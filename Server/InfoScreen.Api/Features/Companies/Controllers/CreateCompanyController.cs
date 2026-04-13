using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Companies.DTOs;
using InfoScreen.Api.Features.Companies.Interfaces;

namespace InfoScreen.Api.Features.Companies.Controllers;

[ApiController]
[Route("api/Company")]
public partial class CreateCompanyController(
    AppDbContext dbContext,
    ICompanyMapper mapper,
    ILogger<CreateCompanyController> logger
) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddAsync(FirmaRequest request)
    {
        Company company = mapper.ToEntity(request);

        bool exists = await dbContext.Company.AnyAsync(f => f.Id == company.Id);
        if (exists)
        {
            LogGuidCollisionDetectedForNewFirma(logger, company.Id, company.Name);
            return BadRequest($"Oops! Firma: {company.Name} finnes allerede.");
        }

        await dbContext.Company.AddAsync(company);
        await dbContext.SaveChangesAsync();

        LogCompanyCreatedWithIdNameAdmin(logger, company.Id, company.Name, User.Identity?.Name);
        FirmaResponse response = mapper.ToResponse(company);
        return CreatedAtRoute("GetCompanyByIdAsync", new { id = response.Id }, response);
    }


    [LoggerMessage(LogLevel.Error, "GUID collision detected for new Firma. Id: {FirmaId}, Navn: {Navn}")]
    static partial void LogGuidCollisionDetectedForNewFirma(ILogger<CreateCompanyController> logger, Guid FirmaId, string Navn);

    [LoggerMessage(LogLevel.Information, "Firma created. Id: {FirmaId}, Navn: {Navn}, User: {User}")]
    static partial void LogCompanyCreatedWithIdNameAdmin(ILogger<CreateCompanyController> logger, Guid FirmaId, string Navn, string User);
}
