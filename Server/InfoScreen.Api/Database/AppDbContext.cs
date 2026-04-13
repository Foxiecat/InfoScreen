using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Features.Auth;
using InfoScreen.Api.Features.Companies;

namespace InfoScreen.Api.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Company> Company { get; set; }
    public DbSet<Admin> Admin { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(255);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(255);
            entity.Property(c => c.Phone).IsRequired().HasMaxLength(50);
            entity.Property(c => c.Floor).IsRequired().HasMaxLength(50);
            entity.Property(c => c.Info).IsRequired().HasMaxLength(2000);
            entity.Property(c => c.Logo).IsRequired().HasMaxLength(500);
            entity.Property(c => c.Map).IsRequired().HasMaxLength(500);
        });

        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(255);
            entity.Property(a => a.PasswordHash).IsRequired().HasMaxLength(255);
            entity.HasIndex(a => a.Name).IsUnique();
        });
    }
}
