using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Database;

namespace InfoScreen.Api.Tests.Unit;

internal static class TestDbContextFactory
{
    public static AppDbContext Create(string? databaseName = null)
    {
        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName ?? Guid.NewGuid().ToString("N"))
            .Options;

        return new AppDbContext(options);
    }
}
