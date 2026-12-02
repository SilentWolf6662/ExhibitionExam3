using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace QuizService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IAnswerOptionQueries.
/// Svarmulighederne ligger inde i spørgsmålene, så de læses derfra.
/// </summary>
public class RedisAnswerOptionQueryHandlerImpl(IConnectionMultiplexer redis, IQuestionQueries questions) : IAnswerOptionQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<AnswerOptionDto>> GetAllAsync() =>
        (await questions.GetAllAsync())
            .SelectMany(q => q.AnswerOptions)
            .ToList();

    public async Task<AnswerOptionDto?> GetAnswerOptionByIdAsync(Guid id)
    {
        // Slår op hvilket spørgsmål svarmuligheden hører til
        var questionId = await _db.HashGetAsync(RedisKeys.AnswerOptionQuestion, id.ToString());
        if (questionId.IsNullOrEmpty)
            return null;

        var question = await questions.GetQuestionByIdAsync(Guid.Parse(questionId.ToString()));

        return question?.AnswerOptions.FirstOrDefault(o => o.Id == id);
    }
}
