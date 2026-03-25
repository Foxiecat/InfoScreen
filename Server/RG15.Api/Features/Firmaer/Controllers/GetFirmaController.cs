using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RG15.Api.Database;
using RG15.Api.Features.Firmaer.DTOs;
using RG15.Api.Features.Firmaer.Interfaces;

namespace RG15.Api.Features.Firmaer.Controllers;

[ApiController]
[Route("api/Firma")]
public class GetFirmaController(
    AppDbContext dbContext,
    IFirmaMapper mapper,
    ILogger<GetFirmaController> logger
) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("{id:guid}", Name = "GetFirmaByIdAsync")]
    public async Task<IActionResult> GetByIdAsync(Guid id)
    {
        logger.LogInformation("Retrieving firma with ID: {Id}", id);
        
        var response = await dbContext.Firma.FirstOrDefaultAsync(firma => firma.Id == id);
        if (response == null)
        {
            logger.LogWarning("Firma not found with ID: {Id}", id);
            return NotFound($"Firma with ID {id} was not found");
        }

        return Ok(response);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        logger.LogInformation("Retrieving all firmaer");

        List<Firma> response = await dbContext.Firma
            .OrderBy(firma => firma.Navn)
            .ToListAsync();
        
        if (response.Count == 0)
        {
            logger.LogInformation("No firmaer found in database");
            return Ok(Enumerable.Empty<FirmaResponse>());
        }

        logger.LogInformation("Found {Count} firmaer", response.Count);
        IEnumerable<FirmaResponse> result = response.Select(mapper.ToResponse);
        return Ok(result);
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}/logo")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> GetLogoAsync(Guid id)
    {
        logger.LogInformation("Retrieving logo for firma ID: {Id}", id);
        
        Firma? firma = await dbContext.Firma.FindAsync(id);
        if (firma is null)
        {
            logger.LogWarning("Logo not found for firma ID: {Id}", id);
            return NotFound("Logo not found");
        }

        Response.Headers.Append("Access-Control-Allow-Origin", "*");
        return File(firma.LogoData, firma.LogoType, firma.LogoName);
    }

    [AllowAnonymous]
    [HttpGet("{id:guid}/kart")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> GetKartAsync(Guid id)
    {
        logger.LogInformation("Retrieving kart for firma ID: {Id}", id);
        
        Firma? firma = await dbContext.Firma.FindAsync(id);
        if (firma is null)
        {
            logger.LogWarning("Kart not found for firma ID: {Id}", id);
            return NotFound("Kart not found");
        }

        Response.Headers.Append("Access-Control-Allow-Origin", "*");
        return File(firma.KartData, firma.KartType, firma.KartName);
    }
}
