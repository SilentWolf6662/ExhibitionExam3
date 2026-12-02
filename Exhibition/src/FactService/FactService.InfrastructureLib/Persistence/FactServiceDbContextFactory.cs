using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FactService.InfrastructureLib.Persistence;

/// <summary>
/// Bruges kun af "dotnet ef migrations add", så migrationer kan laves uden at starte API'et eller en database.
/// Forbindelsen bruges ikke til at lave migrationer, kun til at vælge MySQL-provideren.
/// </summary>
public class FactServiceDbContextFactory : IDesignTimeDbContextFactory<FactServiceDbContext>
{
    public FactServiceDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<FactServiceDbContext>()
            .UseMySQL("Server=localhost;Database=coredb;User=root;Password=design-time",
                mysql => mysql.MigrationsHistoryTable("__EFMigrationsHistory_FactService")) // Samme som i InfrastructureDI
            .Options;

        return new FactServiceDbContext(options);
    }
}