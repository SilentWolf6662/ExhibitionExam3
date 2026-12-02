using Microsoft.EntityFrameworkCore;

namespace Core.InfrastructureLib.Persistence;

// Inde i namespacet, så klassen Exhibition findes før namespacet Exhibition
using Core.DomainLib.Entities;

/// <summary>
/// EF Core database for Core-servicen (MySQL nu, MariaDB senere)
/// </summary>
public class CoreDbContext(DbContextOptions<CoreDbContext> options) : DbContext(options)
{
    public DbSet<Exhibition> Exhibitions => Set<Exhibition>();
    public DbSet<Administrator> Administrators => Set<Administrator>();
    public DbSet<Highscore> Highscores => Set<Highscore>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Henter alle IEntityTypeConfiguration-klasser fra Persistence/Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoreDbContext).Assembly);
    }
}
