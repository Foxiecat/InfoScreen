using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Companies.DTOs;
using InfoScreen.Api.Features.Companies.Interfaces;

namespace InfoScreen.Api.Features.Companies.Controllers;

[ApiController]
[Route("api/Company")]
public class GetCompanyController(
    AppDbContext dbContext,
    ICompanyMapper mapper,
    ILogger<GetCompanyController> logger
) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("{id:guid}", Name = "GetCompanyByIdAsync")]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        Company? response = await dbContext.Company.FirstOrDefaultAsync(firma => firma.Id == id);
        if (response != null)
            return Ok(response);

        logger.LogWarning("Company not found. Id: {FirmaId}", id);
        return NotFound($"Firmaet du leter etter finnes ikke.");
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        List<Company> response = await dbContext.Company
            .OrderBy(firma => firma.Name)
            .ToListAsync();

        if (response.Count == 0)
        {
            logger.LogWarning("No companies found in database");
            return Ok(new List<FirmaResponse>());
        }

        IEnumerable<FirmaResponse> result = response.Select(mapper.ToResponse);
        return Ok(result);
    }
}
