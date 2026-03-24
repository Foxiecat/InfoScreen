using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RG15.Api.Database;
using RG15.Api.Features.Firmaer.DTOs;
using RG15.Api.Features.Firmaer.Interfaces;

namespace RG15.Api.Features.Firmaer.Controllers;

[ApiController]
[Route("api/Firma")]
public class UpdateFirmaController(
    AppDbContext dbContext,
    IFirmaMapper mapper,
    ILogger<UpdateFirmaController> logger
) : ControllerBase
{
    [Authorize]
    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromForm] FirmaRequest request)
    {
        logger.LogInformation("Updating firma with ID: {Id}", id);
        
        try
        {
            Firma? existingFirma = await dbContext.Firma.FindAsync(id);
            if (existingFirma == null)
            {
                logger.LogWarning("Firma not found for update with ID: {Id}", id);
                return NotFound($"Firma with ID {id} was not found");
            }

            // Update only non-null fields
            if (!string.IsNullOrWhiteSpace(request.Navn))
            {
                existingFirma.Navn = request.Navn;
                logger.LogDebug("Updated Navn for firma ID: {Id}", id);
            }

            if (!string.IsNullOrWhiteSpace(request.Epost))
            {
                existingFirma.Epost = request.Epost;
                logger.LogDebug("Updated Epost for firma ID: {Id}", id);
            }

            if (!string.IsNullOrWhiteSpace(request.Etasje))
            {
                existingFirma.Etasje = request.Etasje;
                logger.LogDebug("Updated Etasje for firma ID: {Id}", id);
            }

            if (!string.IsNullOrWhiteSpace(request.Info))
            {
                existingFirma.Info = request.Info;
                logger.LogDebug("Updated Info for firma ID: {Id}", id);
            }

            if (!string.IsNullOrWhiteSpace(request.Telefon))
            {
                existingFirma.Telefon = request.Telefon;
                logger.LogDebug("Updated Telefon for firma ID: {Id}", id);
            }

            // Handle logo update
            if (request.Logo != null)
            {
                existingFirma.LogoData = GetByteArrayFromImage(request.Logo);
                existingFirma.LogoName = Path.GetFileName(request.Logo.FileName);
                existingFirma.LogoType = request.Logo.ContentType;
                logger.LogDebug("Updated Logo for firma ID: {Id}", id);
            }

            // Handle kart update
            if (request.Kart != null)
            {
                existingFirma.KartData = GetByteArrayFromImage(request.Kart);
                existingFirma.KartName = Path.GetFileName(request.Kart.FileName);
                existingFirma.KartType = request.Kart.ContentType;
                logger.LogDebug("Updated Kart for firma ID: {Id}", id);
            }

            await dbContext.SaveChangesAsync();
            
            var response = mapper.ToResponse(existingFirma);
            logger.LogInformation("Successfully updated firma with ID: {Id}", id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to update firma with ID: {Id}", id);
            throw;
        }
    }

    private byte[] GetByteArrayFromImage(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("File is required");

        if (!file.ContentType.StartsWith("image/"))
            throw new ArgumentException("Only image files are allowed");

        if (file.Length > 5 * 1024 * 1024) // 5MB limit
            throw new ArgumentException("File size exceeds 5MB limit");

        try
        {
            using var target = new MemoryStream();
            file.CopyTo(target);
            return target.ToArray();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process file upload: {FileName}", file.FileName);
            throw new InvalidOperationException($"Failed to process file: {file.FileName}");
        }
    }
}
