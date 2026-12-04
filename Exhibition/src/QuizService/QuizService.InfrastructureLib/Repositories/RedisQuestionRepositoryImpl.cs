using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Reflection;
using System.Text.Json;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IQuestionRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisQuestionRepositoryImpl(IConnectionMultiplexer redis) : IQuestionRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task CreateAsync(Question question)
    {
        // Transaktion, så hash, id-set og svarmulighed-opslag altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Question(question.Id), ToHash(question));
        _ = transaction.SetAddAsync(RedisKeys.QuestionIds, question.Id.ToString());
        _ = transaction.HashSetAsync(RedisKeys.AnswerOptionQuestion, ToLookup(question));

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Spørgsmålet kunne ikke gemmes i Redis");
    }

    public async Task<Question?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Question(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Restore(
            id,
            Guid.Parse(fields[RedisKeys.QuestionFields.QuizId]),
            fields[RedisKeys.QuestionFields.Context],
            // Spørgsmål gemt før forklaringen kom med, har ikke feltet
            fields.GetValueOrDefault(RedisKeys.QuestionFields.Explanation, ""),
            Guid.Parse(fields[RedisKeys.QuestionFields.CorrectAnswerId]),
            JsonSerializer.Deserialize<List<RedisKeys.StoredAnswerOption>>(fields[RedisKeys.QuestionFields.AnswerOptions]) ?? [],
            RedisVersion.Read(fields));
    }

    public async Task<Question?> GetByAnswerOptionIdAsync(Guid answerOptionId)
    {
        var questionId = await _db.HashGetAsync(RedisKeys.AnswerOptionQuestion, answerOptionId.ToString());

        return questionId.IsNullOrEmpty ? null : await GetByIdAsync(Guid.Parse(questionId.ToString()));
    }

    // Hele hashen overskrives, så nye svarmuligheder og nyt rigtigt svar kommer med.
    // De gamle svarmuligheders opslag fjernes, da Update kan have udskiftet dem.
    // Gemmes kun hvis ingen andre har ændret eller slettet spørgsmålet, siden det blev hentet (se RedisVersion)
    public async Task UpdateAsync(Question question)
    {
        var key = RedisKeys.Question(question.Id);
        var oldOptionIds = await GetStoredOptionIdsAsync(question.Id);

        var transaction = _db.CreateTransaction();
        RedisVersion.AddConditions(transaction, key, question.Version);

        _ = transaction.HashSetAsync(key, ToHash(question));
        _ = transaction.HashSetAsync(key, RedisVersion.Field, question.Version + 1);
        if (oldOptionIds.Length > 0)
            _ = transaction.HashDeleteAsync(RedisKeys.AnswerOptionQuestion, oldOptionIds);
        _ = transaction.HashSetAsync(RedisKeys.AnswerOptionQuestion, ToLookup(question));

        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("Spørgsmålet er ændret eller slettet af en anden. Hent det igen og prøv igen");
    }

    public async Task DeleteAsync(Question question)
    {
        var oldOptionIds = await GetStoredOptionIdsAsync(question.Id);

        // Transaktion, så hash, id i set og svarmulighed-opslag altid fjernes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.Question(question.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.QuestionIds, question.Id.ToString());
        if (oldOptionIds.Length > 0)
            _ = transaction.HashDeleteAsync(RedisKeys.AnswerOptionQuestion, oldOptionIds);

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Spørgsmålet kunne ikke slettes i Redis");
    }

    // Id'erne på de svarmuligheder der ligger gemt nu (før ændringen)
    private async Task<RedisValue[]> GetStoredOptionIdsAsync(Guid questionId)
    {
        var json = await _db.HashGetAsync(RedisKeys.Question(questionId), RedisKeys.QuestionFields.AnswerOptions);
        if (json.IsNullOrEmpty)
            return [];

        return (JsonSerializer.Deserialize<List<RedisKeys.StoredAnswerOption>>(json.ToString()) ?? [])
            .Select(o => (RedisValue)o.Id.ToString())
            .ToArray();
    }

    private static HashEntry[] ToHash(Question question) =>
    [
        new HashEntry(RedisKeys.QuestionFields.Id, question.Id.ToString()),
        new HashEntry(RedisKeys.QuestionFields.QuizId, question.QuizId.ToString()),
        new HashEntry(RedisKeys.QuestionFields.Context, question.Context),
        new HashEntry(RedisKeys.QuestionFields.Explanation, question.Explanation),
        new HashEntry(RedisKeys.QuestionFields.CorrectAnswerId, question.CorrectAnswerId.ToString()),
        new HashEntry(RedisKeys.QuestionFields.AnswerOptions, JsonSerializer.Serialize(
            question.AnswerOptions.Select(o => new RedisKeys.StoredAnswerOption(o.Id, o.Context, o.SortOrder)))),
    ];

    private static HashEntry[] ToLookup(Question question) =>
        question.AnswerOptions
            .Select(o => new HashEntry(o.Id.ToString(), question.Id.ToString()))
            .ToArray();

    // Genskaber et gemt spørgsmål på samme måde som EF Core gør: via private constructors og private setters.
    // Question.Update kan ikke bruges her, da den laver nye svarmuligheder med nye Id'er,
    // så CorrectAnswerId ikke længere ville passe
    private static Question Restore(Guid id, Guid quizId, string context, string explanation, Guid correctAnswerId, List<RedisKeys.StoredAnswerOption> storedOptions, int version)
    {
        var question = (Question)Activator.CreateInstance(typeof(Question), nonPublic: true)!;
        SetProperty(question, nameof(Question.Id), id);
        SetProperty(question, nameof(Question.QuizId), quizId);
        SetProperty(question, nameof(Question.Context), context);
        SetProperty(question, nameof(Question.Explanation), explanation);
        SetProperty(question, nameof(Question.CorrectAnswerId), correctAnswerId);
        SetProperty(question, nameof(Question.Version), version);

        var options = (List<AnswerOption>)typeof(Question)
            .GetField("_answerOptions", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(question)!;

        foreach (var stored in storedOptions)
        {
            var option = (AnswerOption)Activator.CreateInstance(typeof(AnswerOption), nonPublic: true)!;
            SetProperty(option, nameof(AnswerOption.Id), stored.Id);
            SetProperty(option, nameof(AnswerOption.QuestionId), id);
            SetProperty(option, nameof(AnswerOption.Context), stored.Context);
            SetProperty(option, nameof(AnswerOption.SortOrder), stored.SortOrder);
            options.Add(option);
        }

        return question;
    }

    private static void SetProperty(object target, string name, object value) =>
        target.GetType().GetProperty(name)!.SetValue(target, value);
}
