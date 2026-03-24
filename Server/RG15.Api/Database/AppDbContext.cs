using Microsoft.EntityFrameworkCore;
using RG15.Api.Features.Auth;
using RG15.Api.Features.Firmaer;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.Storage;

namespace RG15.Api.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options, ILogger<AppDbContext> logger) : DbContext(options)
{
    public DbSet<Firma> Firma { get; set; }
    public DbSet<Admin> Admin { get; set; }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await base.SaveChangesAsync(cancellationToken);
            logger.LogDebug("Database changes saved successfully. {Count} entities affected", result);
            return result;
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to save database changes");
            throw;
        }
    }
}
