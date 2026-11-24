using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Reflection;
using System.Text.Json;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IQuizRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisQuizRepositoryImpl(IConnectionMultiplexer redis, IQuestionRepository questions) : IQuizRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(Quiz quiz)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Quiz(quiz.Id), ToHash(quiz));
        _ = transaction.SetAddAsync(RedisKeys.QuizIds, quiz.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Quizzen kunne ikke gemmes i Redis");
    }

    public async Task<Quiz?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Quiz(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        // Ældre quizzer i Redis har ikke feltet endnu
        var exhibitionIds = fields.TryGetValue(RedisKeys.QuizFields.ExhibitionIds, out var json)
            ? JsonSerializer.Deserialize<List<Guid>>(json) ?? []
            : [];

        // Ældre quizzer i Redis har ikke feltet endnu
        var questionIds = fields.TryGetValue(RedisKeys.QuizFields.QuestionIds, out var questionJson)
            ? JsonSerializer.Deserialize<List<Guid>>(questionJson) ?? []
            : [];

        // Spørgsmål er deres eget aggregate, så de hentes for sig. Slettede spørgsmål springes over
        var quizQuestions = new List<Question>();
        foreach (var questionId in questionIds)
        {
            var question = await questions.GetByIdAsync(questionId);
            if (question is not null)
                quizQuestions.Add(question);
        }

        return Restore(
            id,
            fields[RedisKeys.QuizFields.Title],
            exhibitionIds, quizQuestions);
    }

    public async Task UpdateAsync(Quiz quiz) =>
        await _db.HashSetAsync(RedisKeys.Quiz(quiz.Id), ToHash(quiz));

    public async Task DeleteAsync(Quiz quiz)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.Quiz(quiz.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.QuizIds, quiz.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Quizzen kunne ikke slettes i Redis");
    }

    private static HashEntry[] ToHash(Quiz quiz) =>
    [
        new HashEntry(RedisKeys.QuizFields.Id, quiz.Id.ToString()),
        new HashEntry(RedisKeys.QuizFields.Title, quiz.Title),
        new HashEntry(RedisKeys.QuizFields.ExhibitionIds, JsonSerializer.Serialize(quiz.ExhibitionIds)),
        new HashEntry(RedisKeys.QuizFields.QuestionIds, JsonSerializer.Serialize(quiz.questions.Select(q => q.Id))),
    ];

    // Genskaber en gemt Quiz på samme måde som EF Core gør:
    // via den private constructor og private setter på Id, så domænet ikke skal ændres for Redis' skyld
    private static Quiz Restore(Guid id, string title, List<Guid> exhibitionIds, List<Question> questions)
    {
        var quiz = (Quiz)Activator.CreateInstance(typeof(Quiz), nonPublic: true)!;
        typeof(Quiz).GetProperty(nameof(Quiz.Id))!.SetValue(quiz, id);
        quiz.Update(title);

        // Koblingerne til udstillinger lægges direkte i den private liste via den internal constructor
        var links = (List<QuizExhibition>)typeof(Quiz)
            .GetField("_quizExhibitions", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(quiz)!;

        foreach (var exhibitionId in exhibitionIds)
            links.Add((QuizExhibition)Activator.CreateInstance(
                typeof(QuizExhibition), BindingFlags.NonPublic | BindingFlags.Instance, null, [exhibitionId], null)!);

        foreach (var question in questions)
            quiz.AddQuestion(question);

        return quiz;
    }
}
