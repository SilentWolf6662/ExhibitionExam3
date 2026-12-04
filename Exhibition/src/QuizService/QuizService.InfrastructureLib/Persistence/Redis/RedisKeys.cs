namespace QuizService.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Fælles nøgle-format for Redis, så repository (skriv) og query handler (læs) bruger samme struktur.
/// En Quiz gemmes som et hash: "Quiz:{id}" med felterne Id, Title, ExhibitionIds og QuestionIds.
/// Alle Quiz-id'er ligger i et set: "Quizzes".
/// Et spørgsmål gemmes som et hash: "Question:{id}" med felterne Id, QuizId, Context, Explanation, CorrectAnswerId og AnswerOptions.
/// Alle spørgsmåls-id'er ligger i et set: "Questions".
/// Svarmuligheder gemmes inde i spørgsmålet. Hashen "AnswerOptionQuestion" slår op fra svarmulighed-id til spørgsmåls-id.
/// En spiller gemmes som et hash: "Player:{id}". Svarene ligger som JSON i feltet Answers.
/// Alle spiller-id'er ligger i et set: "Players".
/// </summary>
public static class RedisKeys
{
    public const string QuizIds = "Quizzes";

    public const string QuestionIds = "Questions";

    // Hash: felt = svarmulighed-id, værdi = spørgsmåls-id
    public const string AnswerOptionQuestion = "AnswerOptionQuestion";

    public const string PlayerIds = "Players";

    public static string Quiz(Guid id) => $"Quiz:{id}";

    public static string Question(Guid id) => $"Question:{id}";

    public static string AnswerOption(Guid id) => $"AnswerOption:{id}";

    public static string Player(Guid id) => $"Player:{id}";

    public static class QuizFields
    {
        public const string Id = "Id";
        public const string Title = "Title";
        public const string ExhibitionIds = "ExhibitionIds";

        // "True" = udgivet, "False" = kladde. Mangler feltet, er quizzen gemt før kladder kom til, og den er udgivet
        public const string IsPublished = "IsPublished";

        // Den udgivne udgave som JSON (PublishedQuiz). Tom = ingen
        public const string Published = "Published";

        // Spørgsmåls-id'erne gemmes som JSON: ["...", "..."]
        public const string QuestionIds = "QuestionIds";
    }

    public static class QuestionFields
    {
        public const string Id = "Id";
        public const string QuizId = "QuizId";
        public const string Context = "Context";
        public const string Explanation = "Explanation";
        public const string CorrectAnswerId = "CorrectAnswerId";
        public const string AnswerOptions = "AnswerOptions";

        // Svarmulighederne gemmes som JSON: [{ "Id": ..., "Context": ..., "SortOrder": ..., "AnswerOptions": ... }]
    }

    // Svarmulighed som den ligger i JSON-feltet AnswerOptions
    public record StoredAnswerOption(Guid Id, string Context, int SortOrder);

    // Spillersvar som det ligger i JSON-feltet Answers
    public record StoredPlayerAnswer(Guid QuestionId, Guid AnswerOptionId, bool IsCorrect, DateTime AnsweredAt);

    public static class AnswerOptionFields
    {
        public const string Id = "Id";
        public const string Context = "Context";

    }
    public static class PlayerFields
    {
        public const string Id = "Id";
        public const string QuizId = "QuizId";
        public const string StartedAt = "StartedAt";
        public const string FinishedAt = "FinishedAt";
        public const string TotalQuestions = "TotalQuestions";
        public const string CorrectAnswers = "CorrectAnswers";
        public const string IsPreview = "IsPreview";

        // Svarene gemmes som JSON, se StoredPlayerAnswer
        public const string Answers = "Answers";
    }
}