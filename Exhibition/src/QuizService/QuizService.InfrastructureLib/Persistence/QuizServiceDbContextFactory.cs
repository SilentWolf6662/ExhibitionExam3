using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace QuizService.InfrastructureLib.Persistence;

/// <summary>
/// Bruges kun af "dotnet ef migrations add", så migrationer kan laves uden at starte API'et eller en database.
/// Forbindelsen bruges ikke til at lave migrationer, kun til at vælge MySQL-provideren.
/// </summary>
public class QuizServiceDbContextFactory : IDesignTimeDbContextFactory<QuizServiceDbContext>
{
    public QuizServiceDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<QuizServiceDbContext>()
            .UseMySQL("Server=localhost;Database=coredb;User=root;Password=design-time",
                mysql => mysql.MigrationsHistoryTable("__EFMigrationsHistory_QuizService")) // Samme som i InfrastructureDI
            .Options;

        return new QuizServiceDbContext(options);
    }
}