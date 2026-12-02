using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence;
using QuizService.InfrastructureLib.QueryHandlers;
using QuizService.InfrastructureLib.Repositories;
using QuizService.ApplicationLib.Events;
using QuizService.InfrastructureLib.Events;

namespace QuizService.InfrastructureLib.Extensions;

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

    public static IHostApplicationBuilder AddQuizServiceInfrastructure(this IHostApplicationBuilder builder)
    {
        var provider = builder.Configuration["Database:Provider"] ?? "MySql";

        if (provider.Equals("Redis", StringComparison.OrdinalIgnoreCase))
            builder.AddRedisPersistence();
        else
            builder.AddMySqlPersistence();

        // Events til andre services via Dapr. Uafhængigt af databasen
        builder.Services.AddDaprClient();
        builder.Services.AddScoped<IEventPublisher, DaprEventPublisherImpl>();

        return builder;
    }

    /// <summary>
    /// Opretter/opdaterer databasetabellerne ud fra migrationerne. Gør intet når Redis bruges.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static async Task ApplyQuizServiceMigrationsAsync(this IHost app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetService<QuizServiceDbContext>();

        if (db is not null)
            await db.Database.MigrateAsync();
    }

    private static void AddRedisPersistence(this IHostApplicationBuilder builder)
    {
        // "exhibitiondb" er navnet på Redis-ressourcen i AppHost
        builder.AddRedisClient("exhibitiondb");

        builder.Services.AddScoped<IQuizQueries, RedisQuizQueryHandlerImpl>();
        builder.Services.AddScoped<IQuizRepository, RedisQuizRepositoryImpl>();

        builder.Services.AddScoped<IQuestionQueries, RedisQuestionQueryHandlerImpl>();
        builder.Services.AddScoped<IQuestionRepository, RedisQuestionRepositoryImpl>();

        builder.Services.AddScoped<IAnswerOptionQueries, RedisAnswerOptionQueryHandlerImpl>();

        builder.Services.AddScoped<IPlayerQueries, RedisPlayerQueryHandlerImpl>();
        builder.Services.AddScoped<IPlayerRepository, RedisPlayerRepositoryImpl>();
    }

    private static void AddMySqlPersistence(this IHostApplicationBuilder builder)
    {
        // "coredb" er navnet på MySQL-databasen i AppHost
        var connectionString = builder.Configuration.GetConnectionString("coredb")
            ?? throw new InvalidOperationException("Connection string 'coredb' mangler");

        // Egen historik-tabel, fordi Core, QuizService og FactService deler databasen "coredb"
        builder.Services.AddDbContext<QuizServiceDbContext>(options => options.UseMySQL(connectionString,
            mysql => mysql.MigrationsHistoryTable("__EFMigrationsHistory_QuizService")));

        builder.Services.AddScoped<IQuizQueries, EfQuizQueryHandlerImpl>();
        builder.Services.AddScoped<IQuizRepository, EfQuizRepositoryImpl>();

        builder.Services.AddScoped<IQuestionQueries, EfQuestionQueryHandlerImpl>();
        builder.Services.AddScoped<IQuestionRepository, EfQuestionRepositoryImpl>();

        builder.Services.AddScoped<IAnswerOptionQueries, EfAnswerOptionQueryHandlerImpl>();

        builder.Services.AddScoped<IPlayerQueries, EfPlayerQueryHandlerImpl>();
        builder.Services.AddScoped<IPlayerRepository, EfPlayerRepositoryImpl>();
    }
}
