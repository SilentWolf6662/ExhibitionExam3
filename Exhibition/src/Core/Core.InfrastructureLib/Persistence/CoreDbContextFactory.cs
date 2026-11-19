using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.InfrastructureLib.Persistence;

/// <summary>
/// Bruges kun af "dotnet ef migrations add", så migrationer kan laves uden at starte API'et eller en database.
/// Forbindelsen bruges ikke til at lave migrationer, kun til at vælge MySQL-provideren.
/// </summary>
public class CoreDbContextFactory : IDesignTimeDbContextFactory<CoreDbContext>
{
    public CoreDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<CoreDbContext>()
            .UseMySQL("Server=localhost;Database=coredb;User=root;Password=design-time")
            .Options;

        return new CoreDbContext(options);
    }
}
