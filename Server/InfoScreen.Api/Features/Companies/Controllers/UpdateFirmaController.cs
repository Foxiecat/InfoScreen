using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InfoScreen.Api.Database;
using InfoScreen.Api.Features.Companies.DTOs;
using InfoScreen.Api.Features.Companies.Interfaces;

namespace InfoScreen.Api.Features.Companies.Controllers;

[ApiController]
[Route("api/Company")]
public partial class UpdateFirmaController(
    AppDbContext dbContext,
    ICompanyMapper mapper,
    ILogger<UpdateFirmaController> logger
) : ControllerBase
{
    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, FirmaRequest request)
{
    Company? existingFirma = await dbContext.Company.FindAsync(id);
    if (existingFirma == null)
    {
        logger.LogWarning("Firma not found for update. Id: {FirmaId}", id);
        return NotFound($"Firma with ID {id} was not found");
    }

    if (!string.IsNullOrWhiteSpace(request.Name))    existingFirma.Name    = request.Name;
    if (!string.IsNullOrWhiteSpace(request.Email))   existingFirma.Email   = request.Email;
    if (!string.IsNullOrWhiteSpace(request.Floor))  existingFirma.Floor  = request.Floor;
    if (!string.IsNullOrWhiteSpace(request.Info))    existingFirma.Info    = request.Info;
    if (!string.IsNullOrWhiteSpace(request.Phone)) existingFirma.Phone = request.Phone;

    if (request.Logo != null)
    {
        existingFirma.Logo = request.Logo;
    }

    if (request.Map != null)
    {
        existingFirma.Map = request.Map;
    }

    await dbContext.SaveChangesAsync();

    LogFirmaUpdatedWithId(logger, id, existingFirma.Name, User.Identity?.Name);
    FirmaResponse response = mapper.ToResponse(existingFirma);
    return Ok(response);
}

    private static byte[] GetByteArrayFromImage(IFormFile file)
{
    if (file == null || file.Length == 0)
        throw new ArgumentException("File is required");

    if (!file.ContentType.StartsWith("image/"))
        throw new ArgumentException("Only image files are allowed");

    if (file.Length > 5 * 1024 * 1024)
        throw new ArgumentException("File size exceeds 5MB limit");

    using MemoryStream target = new();
    file.CopyTo(target);
    return target.ToArray();
}

    [LoggerMessage(LogLevel.Information, "Firma updated. Id: {FirmaId}, Navn: {Navn}, User: {User}")]
    static partial void LogFirmaUpdatedWithId(ILogger<UpdateFirmaController> logger, Guid FirmaId, string Navn, string User);
}
