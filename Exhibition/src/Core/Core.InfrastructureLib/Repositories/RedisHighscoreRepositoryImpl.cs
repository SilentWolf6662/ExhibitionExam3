using Core.ApplicationLib.Repositories;
using Core.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Globalization;

namespace Core.InfrastructureLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// Midlertidig Redis-implementering af IHighscoreRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisHighscoreRepositoryImpl(IConnectionMultiplexer redis) : IHighscoreRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(Highscore highscore)
    {
        // Transaktion, så hash og quizzens id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Highscore(highscore.Id), ToHash(highscore));
        _ = transaction.SetAddAsync(RedisKeys.HighscoresForQuiz(highscore.QuizId), highscore.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Highscoren kunne ikke gemmes i Redis");
    }

    public async Task<Highscore?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Highscore(id));
        return hash.Length == 0 ? null : Restore(hash);
    }

    // Hele hashen overskrives med det nye bedste resultat
    public async Task UpdateAsync(Highscore highscore) =>
        await _db.HashSetAsync(RedisKeys.Highscore(highscore.Id), ToHash(highscore));

    public async Task DeleteByQuizIdAsync(Guid quizId)
    {
        var ids = await _db.SetMembersAsync(RedisKeys.HighscoresForQuiz(quizId));

        // Transaktion, så alle highscores og quizzens set fjernes samlet
        var transaction = _db.CreateTransaction();

        foreach (var id in ids)
            _ = transaction.KeyDeleteAsync(RedisKeys.Highscore(Guid.Parse(id.ToString())));

        _ = transaction.KeyDeleteAsync(RedisKeys.HighscoresForQuiz(quizId));

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Highscorene kunne ikke nulstilles i Redis");
    }

    private static HashEntry[] ToHash(Highscore highscore) =>
    [
        new HashEntry(RedisKeys.HighscoreFields.Id, highscore.Id.ToString()),
        new HashEntry(RedisKeys.HighscoreFields.QuizId, highscore.QuizId.ToString()),
        new HashEntry(RedisKeys.HighscoreFields.CorrectAnswers, highscore.CorrectAnswers),
        new HashEntry(RedisKeys.HighscoreFields.TotalQuestions, highscore.TotalQuestions),
        new HashEntry(RedisKeys.HighscoreFields.AchievedAt, highscore.AchievedAt.ToString("O")),
    ];

    // Highscore har en public constructor med alle værdier, så reflection er ikke nødvendig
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
