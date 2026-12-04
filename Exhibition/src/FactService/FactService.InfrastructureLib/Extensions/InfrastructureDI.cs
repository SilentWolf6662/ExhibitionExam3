using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence;
using FactService.InfrastructureLib.QueryHandlers;
using FactService.InfrastructureLib.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FactService.InfrastructureLib.Extensions;

/// <summary>
/// Registrerer Infrastructure-lagets services i DI-containeren
/// </summary>
public static class InfrastructureDI
{
    /// <summary>
    /// Tilføjer database-forbindelse, repositories og query handlers fra QuizService.InfrastructureLib.
    /// Databasen vælges med "Database:Provider" ("MySql" er standard, "Redis" skal vælges), som AppHost sætter.
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>

    public static IHostApplicationBuilder AddFactServiceInfrastructure(this IHostApplicationBuilder builder)
    {
        var provider = builder.Configuration["Database:Provider"] ?? "MySql";

        if (provider.Equals("Redis", StringComparison.OrdinalIgnoreCase))
            builder.AddRedisPersistence();
        else
            builder.AddMySqlPersistence();

        return builder;
    }

    /// <summary>
    /// Opretter/opdaterer databasetabellerne ud fra migrationerne. Gør intet når Redis bruges.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static async Task ApplyFactServiceMigrationsAsync(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetService<FactServiceDbContext>();

        if (db is not null)
            await db.Database.MigrateAsync();
    }

    private static void AddRedisPersistence(this IHostApplicationBuilder builder)
    {
        // "exhibitiondb" er navnet på Redis-ressourcen i AppHost
        builder.AddRedisClient("exhibitiondb");

        builder.Services.AddScoped<IFactPageQueries, RedisFactPageQueryHandlerImpl>();
        builder.Services.AddScoped<IFactPageRepository, RedisFactPageRepositoryImpl>();

        builder.Services.AddScoped<IFactBoxQueries, RedisFactBoxQueryHandlerImpl>();
        builder.Services.AddScoped<IFactBoxRepository, RedisFactBoxRepositoryImpl>();
        
        builder.Services.AddScoped<IMediaBoxQueries, RedisMediaBoxQueryHandlerImpl>();
        builder.Services.AddScoped<IMediaBoxRepository, RedisMediaBoxRepositoryImpl>();

        builder.Services.AddScoped<IPageContentQueries, RedisPageContentQueryHandlerImpl>();
        builder.Services.AddScoped<IPageContentRepository, RedisPageContentRepositoryImpl>();
    }

    private static void AddMySqlPersistence(this IHostApplicationBuilder builder)
    {
        // "coredb" er navnet på MySQL-databasen i AppHost
        var connectionString = builder.Configuration.GetConnectionString("coredb")
            ?? throw new InvalidOperationException("Connection string 'coredb' mangler");

        // Egen historik-tabel, fordi Core, QuizService og FactService deler databasen "coredb"
        builder.Services.AddDbContext<FactServiceDbContext>(options => options.UseMySQL(connectionString,
            mysql => mysql.MigrationsHistoryTable("__EFMigrationsHistory_FactService")));

        builder.Services.AddScoped<IFactPageQueries, EfFactPageQueryHandlerImpl>();
        builder.Services.AddScoped<IFactPageRepository, EfFactPageRepositoryImpl>();

        builder.Services.AddScoped<IFactBoxQueries, EfFactBoxQueryHandlerImpl>();
        builder.Services.AddScoped<IFactBoxRepository, EfFactBoxRepositoryImpl>();

        builder.Services.AddScoped<IMediaBoxQueries, EfMediaBoxQueryHandlerImpl>();
        builder.Services.AddScoped<IMediaBoxRepository, EfMediaBoxRepositoryImpl>();

        builder.Services.AddScoped<IPageContentQueries, EfPageContentQueryHandlerImpl>();
        builder.Services.AddScoped<IPageContentRepository, EfPageContentRepositoryImpl>();
    }
}
