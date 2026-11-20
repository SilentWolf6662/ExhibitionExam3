using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace QuizService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IQuestionQueries.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisQuestionQueryHandlerImpl(IConnectionMultiplexer redis) : IQuestionQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<QuestionDto>> GetAllAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.QuestionIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.Question(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes
            .Where(h => h.Length > 0)
            .Select(ToDto)
            .ToList();
    }

    public async Task<QuestionDto?> GetQuestionByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Question(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    private static QuestionDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new QuestionDto(
            Guid.Parse(fields[RedisKeys.QuestionFields.Id]),
            fields[RedisKeys.QuestionFields.Context],
            Guid.Parse(fields[RedisKeys.QuestionFields.CorrectAnswerId]));
    }
}
