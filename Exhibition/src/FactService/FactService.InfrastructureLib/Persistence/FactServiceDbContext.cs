using FactService.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.Persistence;

/// <summary>
/// EF Core database for Fact-servicen (MySQL nu, MariaDB senere)
/// </summary>
public class FactServiceDbContext(DbContextOptions<FactServiceDbContext> options) : DbContext(options)
{
    public DbSet<FactPage> FactPages => Set<FactPage>();
    public DbSet<FactBox> FactBoxes => Set<FactBox>();
    public DbSet<MediaBox> MediaBoxes => Set<MediaBox>();

    // Indholdet på de faste sider (Affaldshierarki og "Hvad sker der med...?")
    public DbSet<PageContent> PageContents => Set<PageContent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Henter alle IEntityTypeConfiguration-klasser fra Persistence/Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FactServiceDbContext).Assembly);
    }
}
