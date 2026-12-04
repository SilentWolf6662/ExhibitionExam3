using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence.Redis;
using QuizService.InfrastructureLib.Repositories;
using StackExchange.Redis;
using System.Text.Json;

namespace QuizService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IQuizQueries.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisQuizQueryHandlerImpl(IConnectionMultiplexer redis) : IQuizQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<QuizDto>> GetAllAsync() =>
        (await GetAllHashesAsync())
            .Select(ToDto)
            .ToList();

    public async Task<QuizDto?> GetQuizByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Quiz(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    // Redis kan ikke søge i felter, så alle quizzer hentes og filtreres her. Fint til den midlertidige løsning
    public async Task<IReadOnlyList<QuizDto>> GetQuizzesByExhibitionIdAsync(Guid id) =>
        (await GetAllHashesAsync())
            .Where(h => GetExhibitionIds(h).Contains(id))
            .Select(ToDto)
            .ToList();





    private async Task<HashEntry[][]> GetAllHashesAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.QuizIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.Quiz(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes.Where(h => h.Length > 0).ToArray();
    }

    private static List<Guid> GetExhibitionIds(HashEntry[] hash)
    {
        var json = hash.FirstOrDefault(e => e.Name == RedisKeys.QuizFields.ExhibitionIds).Value;

        return json.IsNullOrEmpty ? [] : JsonSerializer.Deserialize<List<Guid>>(json.ToString()) ?? [];
    }

    private static QuizDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new QuizDto(
            Guid.Parse(fields[RedisKeys.QuizFields.Id]),
            fields[RedisKeys.QuizFields.Title],
            GetExhibitionIds(hash),
            RedisQuizRepositoryImpl.IsPublished(fields),
            RedisQuizRepositoryImpl.Published(fields)?.Title);
    }
}
