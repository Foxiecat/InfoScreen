using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RG15.Api.Database;
using RG15.Api.Features.Firmaer.DTOs;
using RG15.Api.Features.Firmaer.Interfaces;

namespace RG15.Api.Features.Firmaer.Controllers;

[ApiController]
[Route("api/Firma")]
public class CreateFirmaController(
    AppDbContext dbContext,
    IFirmaMapper mapper,
    ILogger<CreateFirmaController> logger
) : ControllerBase
{
    [Authorize]
    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> AddAsync([FromForm] FirmaRequest request)
    {
        logger.LogInformation("Creating new firma: {Navn}", request.Navn);
        
        try
        {
            Firma? firma = new()
            {
                Id = Guid.NewGuid(),
                Navn = request.Navn,
                Etasje = request.Etasje,
                Info = request.Info,
                Epost = request.Epost,
                Telefon = request.Telefon,
                LogoData = GetByteArrayFromImage(request.Logo),
                LogoName = Path.GetFileName(request.Logo.FileName),
                LogoType = request.Logo.ContentType,
                KartData = GetByteArrayFromImage(request.Kart),
                KartName = Path.GetFileName(request.Kart.FileName),
                KartType = request.Kart.ContentType,
            };

            bool checkIfFirmaExist = await dbContext.Firma.AnyAsync(f => f.Id == firma.Id);
            if (checkIfFirmaExist)
            {
                logger.LogWarning("Firma already exists: {Navn}", firma.Navn);
                return BadRequest($"Oops! Firma: {firma.Navn} finnes allerede.");
            }

            await dbContext.Firma.AddAsync(firma);
            await dbContext.SaveChangesAsync();

            var response = mapper.ToResponse(firma);
            logger.LogInformation("Successfully created firma with ID: {Id}", firma.Id);

            return CreatedAtRoute("GetFirmaByIdAsync", new { id = response.Id }, response);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create firma: {Navn}", request.Navn);
            throw new Exception(ex.Message);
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
