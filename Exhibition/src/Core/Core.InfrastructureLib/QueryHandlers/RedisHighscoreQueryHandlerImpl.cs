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
        var highscores = await GetAllForQuizAsync(quizId);

        // Redis kan ikke sortere hashes, så det sker her
        return highscores
            .OrderByDescending(h => h.ScorePercentage)
            .ThenBy(h => h.AchievedAt)
            .Take(count)
            .Select(ToDto)
            .ToList();
    }

    public async Task<HighscoreDto?> GetByIdAsync(Guid id)
    {
        var highscore = await GetHighscoreAsync(id);
        return highscore is null ? null : ToDto(highscore);
    }

    public async Task<HighscoreComparisonDto?> GetComparisonAsync(Guid playerId)
    {
        var own = await GetHighscoreAsync(playerId);
        if (own is null)
            return null;

        var all = await GetAllForQuizAsync(own.QuizId);

        var comparison = HighscoreComparison.Calculate(own.ScorePercentage, all.Select(h => h.ScorePercentage).ToList());
        return new HighscoreComparisonDto(comparison.TotalPlayers, comparison.BetterThanPercentage, comparison.AveragePercentage);
    }

    private async Task<Highscore?> GetHighscoreAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Highscore(id));
        return hash.Length == 0 ? null : Restore(hash);
    }

    // Alle resultater for quizzen. Hashene hentes i én omgang (pipelining) i stedet for én request ad gangen
    private async Task<List<Highscore>> GetAllForQuizAsync(Guid quizId)
    {
        var ids = await _db.SetMembersAsync(RedisKeys.HighscoresForQuiz(quizId));
        if (ids.Length == 0)
            return [];

        var hashes = await Task.WhenAll(ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.Highscore(Guid.Parse(id.ToString())))));

        return hashes.Where(h => h.Length > 0).Select(Restore).ToList();
    }

    private static HighscoreDto ToDto(Highscore h) =>
        new(h.PlayerNumber.ToString(), h.ScorePercentage, h.CorrectAnswers, h.TotalQuestions, h.AchievedAt);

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
