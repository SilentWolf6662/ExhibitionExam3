using Exhibition.SharedKernelLib.Exceptions;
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

        foreach (var question in quiz.Questions)
            await questions.CreateAsync(question);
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

        // Spørgsmålene ligger under deres egne nøgler i Redis, så de hentes for sig. Slettede springes over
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
            exhibitionIds, quizQuestions,
            IsPublished(fields),
            Published(fields),
            RedisVersion.Read(fields));
    }

    // Quizzen gemmes, og dens spørgsmål synkroniseres: nye oprettes, fjernede slettes.
    // Eksisterende spørgsmål røres ikke, da Quiz ikke ændrer dem (de rettes via IQuestionRepository).
    // Ellers kunne en omdøbning af quizzen overskrive en anden admins ændring af et spørgsmål.
    // Quizzen gemmes kun hvis ingen andre har ændret eller slettet den, siden den blev hentet (se RedisVersion).
    // Det tjekkes før spørgsmålene røres, så en afvist opdatering ikke efterlader halve ændringer
    public async Task UpdateAsync(Quiz quiz)
    {
        var key = RedisKeys.Quiz(quiz.Id);
        var storedIds = await GetStoredQuestionIdsAsync(quiz.Id);

        var transaction = _db.CreateTransaction();
        RedisVersion.AddConditions(transaction, key, quiz.Version);

        _ = transaction.HashSetAsync(key, ToHash(quiz));
        _ = transaction.HashSetAsync(key, RedisVersion.Field, quiz.Version + 1);

        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("Quizzen er ændret eller slettet af en anden. Hent den igen og prøv igen");

        foreach (var question in quiz.Questions)
        {
            if (!storedIds.Contains(question.Id))
                await questions.CreateAsync(question);
        }

        var currentIds = quiz.Questions.Select(q => q.Id).ToList();
        foreach (var removedId in storedIds.Except(currentIds))
        {
            var removed = await questions.GetByIdAsync(removedId);
            if (removed is not null)
                await questions.DeleteAsync(removed);
        }
    }

    public async Task DeleteAsync(Quiz quiz)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        // Spørgsmålene hører kun til denne quiz, så de slettes med den
        foreach (var question in quiz.Questions)
            await questions.DeleteAsync(question);

        _ = transaction.KeyDeleteAsync(RedisKeys.Quiz(quiz.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.QuizIds, quiz.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Quizzen kunne ikke slettes i Redis");
    }

    // Id'erne på de spørgsmål der ligger gemt nu (før ændringen)
    private async Task<List<Guid>> GetStoredQuestionIdsAsync(Guid quizId)
    {
        var json = await _db.HashGetAsync(RedisKeys.Quiz(quizId), RedisKeys.QuizFields.QuestionIds);
        return json.IsNullOrEmpty
            ? []
            : JsonSerializer.Deserialize<List<Guid>>(json.ToString()) ?? [];
    }

    private static HashEntry[] ToHash(Quiz quiz) =>
    [
        new HashEntry(RedisKeys.QuizFields.Id, quiz.Id.ToString()),
        new HashEntry(RedisKeys.QuizFields.Title, quiz.Title),
        new HashEntry(RedisKeys.QuizFields.ExhibitionIds, JsonSerializer.Serialize(quiz.ExhibitionIds)),
        new HashEntry(RedisKeys.QuizFields.IsPublished, quiz.IsPublished.ToString()),
        new HashEntry(RedisKeys.QuizFields.Published, quiz.Published is null ? "" : JsonSerializer.Serialize(quiz.Published)),
        new HashEntry(RedisKeys.QuizFields.QuestionIds, JsonSerializer.Serialize(quiz.Questions.Select(q => q.Id))),
    ];

    // Genskaber en gemt Quiz på samme måde som EF Core gør:
    // via den private constructor og private setter på Id, så domænet ikke skal ændres for Redis' skyld
    // Quizzer gemt før kladder kom til har ikke feltet, og de er udgivet
    internal static bool IsPublished(Dictionary<string, string> fields) =>
        !fields.TryGetValue(RedisKeys.QuizFields.IsPublished, out var value) || !bool.TryParse(value, out var published) || published;

    // Den udgivne udgave. Mangler feltet (ældre data) eller er det tomt, er der ingen
    internal static PublishedQuiz? Published(Dictionary<string, string> fields) =>
        fields.TryGetValue(RedisKeys.QuizFields.Published, out var json) && !string.IsNullOrEmpty(json)
            ? JsonSerializer.Deserialize<PublishedQuiz>(json)
            : null;

    private static Quiz Restore(Guid id, string title, List<Guid> exhibitionIds, List<Question> questions, bool isPublished,
        PublishedQuiz? published, int version)
    {
        var quiz = (Quiz)Activator.CreateInstance(typeof(Quiz), nonPublic: true)!;
        typeof(Quiz).GetProperty(nameof(Quiz.Id))!.SetValue(quiz, id);
        typeof(Quiz).GetProperty(nameof(Quiz.Version))!.SetValue(quiz, version);
        typeof(Quiz).GetProperty(nameof(Quiz.IsPublished))!.SetValue(quiz, isPublished);
        typeof(Quiz).GetProperty(nameof(Quiz.Published))!.SetValue(quiz, published);
        quiz.Update(title);

        // Koblingerne til udstillinger lægges direkte i den private liste via den internal constructor
        var links = (List<QuizExhibition>)typeof(Quiz)
            .GetField("_quizExhibitions", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(quiz)!;

        foreach (var exhibitionId in exhibitionIds)
            links.Add((QuizExhibition)Activator.CreateInstance(
                typeof(QuizExhibition), BindingFlags.NonPublic | BindingFlags.Instance, null, [exhibitionId], null)!);

        var questionList = (List<Question>)typeof(Quiz)
            .GetField("_questions", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(quiz)!;

        questionList.AddRange(questions);

        return quiz;
    }
}
