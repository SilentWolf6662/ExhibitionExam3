using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Text.Json;
using static QuizService.InfrastructureLib.Persistence.Redis.RedisKeys;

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
        var ids = await _db.SetMembersAsync(QuestionIds);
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

    public async Task<IReadOnlyList<QuestionDto>> GetByQuizIdAsync(Guid quizId)
    {
        var ids = await _db.SetMembersAsync(QuestionIds);
        if (ids.Length == 0)
            return [];

        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.Question(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        // Kun spørgsmål hvor feltet QuizId matcher
        var quizIdText = quizId.ToString();
        return hashes
            .Where(h => h.Any(e => e.Name == QuestionFields.QuizId && e.Value == quizIdText))
            .Select(ToDto)
            .ToList();
    }





    private static QuestionDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());
        var questionId = Guid.Parse(fields[QuestionFields.Id]);

        var options = (JsonSerializer.Deserialize<List<StoredAnswerOption>>(fields[QuestionFields.AnswerOptions]) ?? [])
            .OrderBy(o => o.SortOrder)
            .Select(o => new AnswerOptionDto(o.Id, questionId, o.Context))
            .ToList();

        return new QuestionDto(
            questionId,
            fields[QuestionFields.Context],
            // Spørgsmål gemt før forklaringen kom med, har ikke feltet
            fields.GetValueOrDefault(QuestionFields.Explanation, ""),
            Guid.Parse(fields[QuestionFields.CorrectAnswerId]),
            options);
    }
}
