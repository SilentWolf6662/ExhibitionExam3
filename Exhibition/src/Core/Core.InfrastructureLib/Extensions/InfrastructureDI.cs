using Core.ApplicationLib.Repositories;
using Core.ApplicationLib.Security;
using Core.FacadeLib.Queries.Interfaces;
using Core.InfrastructureLib.Persistence;
using Core.InfrastructureLib.QueryHandlers;
using Core.InfrastructureLib.Repositories;
using Core.InfrastructureLib.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Core.InfrastructureLib.Extensions;

/// <summary>
/// Registrerer Infrastructure-lagets services i DI-containeren
/// </summary>
public static class InfrastructureDI
{
    /// <summary>
    /// Tilføjer database-forbindelse, repositories og query handlers fra Core.InfrastructureLib.
    /// Databasen vælges med "Database:Provider" ("MySql" er standard, "Redis" skal vælges), som AppHost sætter.
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static IHostApplicationBuilder AddCoreInfrastructure(this IHostApplicationBuilder builder)
    {
        var provider = builder.Configuration["Database:Provider"] ?? "MySql";

        if (provider.Equals("Redis", StringComparison.OrdinalIgnoreCase))
            builder.AddRedisPersistence();
        else
            builder.AddMySqlPersistence();

        // Login: hashing af adgangskoder og JWT. Uafhængigt af databasen
        builder.Services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        builder.Services.AddSingleton<ITokenService, JwtTokenService>();

        return builder;
    }

    /// <summary>
    /// Opretter/opdaterer databasetabellerne ud fra migrationerne. Gør intet når Redis bruges.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static async Task ApplyCoreMigrationsAsync(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetService<CoreDbContext>();

        if (db is not null)
            await db.Database.MigrateAsync();
    }

    private static void AddRedisPersistence(this IHostApplicationBuilder builder)
    {
        // "exhibitiondb" er navnet på Redis-ressourcen i AppHost
        builder.AddRedisClient("exhibitiondb");

        builder.Services.AddScoped<IExhibitionQueries, RedisExhibitionQueryHandlerImpl>();
        builder.Services.AddScoped<IExhibitionRepository, RedisExhibitionRepositoryImpl>();
        builder.Services.AddScoped<IAdministratorRepository, RedisAdministratorRepositoryImpl>();
        builder.Services.AddScoped<IHighscoreQueries, RedisHighscoreQueryHandlerImpl>();
        builder.Services.AddScoped<IHighscoreRepository, RedisHighscoreRepositoryImpl>();
    }

    private static void AddMySqlPersistence(this IHostApplicationBuilder builder)
    {
        // "coredb" er navnet på MySQL-databasen i AppHost
        var connectionString = builder.Configuration.GetConnectionString("coredb")
            ?? throw new InvalidOperationException("Connection string 'coredb' mangler");

        builder.Services.AddDbContext<CoreDbContext>(options => options.UseMySQL(connectionString));

        builder.Services.AddScoped<IExhibitionQueries, EfExhibitionQueryHandlerImpl>();
        builder.Services.AddScoped<IExhibitionRepository, EfExhibitionRepositoryImpl>();
        builder.Services.AddScoped<IAdministratorRepository, EfAdministratorRepositoryImpl>();
        builder.Services.AddScoped<IHighscoreQueries, EfHighscoreQueryHandlerImpl>();
        builder.Services.AddScoped<IHighscoreRepository, EfHighscoreRepositoryImpl>();
    }
}
