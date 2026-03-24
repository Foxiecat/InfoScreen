using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RG15.Api.Database;
using RG15.Api.Features.Firmaer.Interfaces;

namespace RG15.Api.Features.Firmaer.Controllers;

[ApiController]
[Route("api/Firma")]
public class DeleteFirmaController(
    AppDbContext dbContext,
    ILogger<DeleteFirmaController> logger
) : ControllerBase
{
    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteByIdAsync(Guid id)
    {
        logger.LogInformation("Deleting firma with ID: {Id}", id);
        
        try
        {
            Firma? existingFirma = await dbContext.Firma.FindAsync(id);
            if (existingFirma == null)
            {
                logger.LogWarning("Firma not found for deletion with ID: {Id}", id);
                return NotFound($"Firma with ID {id} was not found");
            }

            dbContext.Firma.Remove(existingFirma);
            await dbContext.SaveChangesAsync();
            
            logger.LogInformation("Successfully deleted firma with ID: {Id}", id);
            return Ok();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete firma with ID: {Id}", id);
            throw;
        }
    }
}
