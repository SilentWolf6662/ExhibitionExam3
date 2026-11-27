using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;
using Core.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Globalization;

namespace Core.InfrastructureLib.QueryHandlers;

using Core.DomainLib.Entities;

/// <summary>
/// Midlertidig Redis-implementering af IHighscoreQueries.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisHighscoreQueryHandlerImpl(IConnectionMultiplexer redis) : IHighscoreQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<HighscoreDto>> GetTopForQuizAsync(Guid quizId, int count)
    {
        var ids = await _db.SetMembersAsync(RedisKeys.HighscoresForQuiz(quizId));
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.Highscore(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        // Redis kan ikke sortere hashes, så det sker her. Fint til den midlertidige løsning
        return hashes
            .Where(h => h.Length > 0)
            .Select(Restore)
            .OrderByDescending(h => h.ScorePercentage)
            .ThenBy(h => h.AchievedAt)
            .Take(count)
            .Select(h => new HighscoreDto(h.PlayerNumber.ToString(), h.ScorePercentage, h.CorrectAnswers, h.TotalQuestions, h.AchievedAt))
            .ToList();
    }

    public async Task<HighscoreDto?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Highscore(id));
        if (hash.Length == 0)
            return null;

        var h = Restore(hash);
        return new HighscoreDto(h.PlayerNumber.ToString(), h.ScorePercentage, h.CorrectAnswers, h.TotalQuestions, h.AchievedAt);
    }

    private static Highscore Restore(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new Highscore(
            Guid.Parse(fields[RedisKeys.HighscoreFields.Id]),
            Guid.Parse(fields[RedisKeys.HighscoreFields.QuizId]),
            int.Parse(fields[RedisKeys.HighscoreFields.CorrectAnswers]),
            int.Parse(fields[RedisKeys.HighscoreFields.TotalQuestions]),
            DateTime.Parse(fields[RedisKeys.HighscoreFields.AchievedAt], null, DateTimeStyles.RoundtripKind));
    }
}
