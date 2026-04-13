using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InfoScreen.Api.Database;

namespace InfoScreen.Api.Features.Companies.Controllers;

[ApiController]
[Route("api/Company")]
public partial class DeleteFirmaController(
    AppDbContext dbContext,
    ILogger<DeleteFirmaController> logger
) : ControllerBase
{
    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteByIdAsync(Guid id)
    {
        Company? existingFirma = await dbContext.Company.FindAsync(id);
        if (existingFirma == null)
        {
            logger.LogWarning("Firma not found for deletion. Id: {FirmaId}", id);
            return NotFound($"Firma with ID {id} was not found");
        }

        dbContext.Company.Remove(existingFirma);
        await dbContext.SaveChangesAsync();

        LogFirmaDeletedWithId(logger, id, existingFirma.Name, User.Identity?.Name);
        return Ok();
    }

    [LoggerMessage(LogLevel.Information, "Firma deleted. Id: {FirmaId}, Navn: {Navn}, User: {User}")]
    static partial void LogFirmaDeletedWithId(ILogger<DeleteFirmaController> logger, Guid FirmaId, string Navn, string User);
}
