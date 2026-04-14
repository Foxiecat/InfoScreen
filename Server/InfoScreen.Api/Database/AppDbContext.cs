using Microsoft.EntityFrameworkCore;
using InfoScreen.Api.Features.Auth;
using InfoScreen.Api.Features.Companies;

namespace InfoScreen.Api.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Company> Company { get; set; }
    public DbSet<Admin> Admin { get; set; }
}
