namespace Core.InfrastructureLib.Persistence.Redis;

/// <summary>
/// Fælles nøgle-format for Redis, så repository (skriv) og query handler (læs) bruger samme struktur.
/// En udstilling gemmes som et hash: "exhibition:{id}" med felterne Id, Title og Description.
/// Alle udstillings-id'er ligger i et set: "exhibitions".
/// </summary>
public static class RedisKeys
{
    public const string ExhibitionIds = "exhibitions";

    public static string Exhibition(Guid id) => $"exhibition:{id}";

    public static class ExhibitionFields
    {
        public const string Id = "Id";
        public const string Title = "Title";
        public const string Description = "Description";
        public const string Theme = "Theme";
    }

    // En admin gemmes som et hash: "administrator:{id}" med felterne Id, Username og PasswordHash.
    // Hashen "administrator-usernames" slår op fra brugernavn til id (bruges ved login og til at sikre unikke navne)
    public const string AdministratorUsernames = "administrator-usernames";

    public static string Administrator(Guid id) => $"administrator:{id}";

    public static class AdministratorFields
    {
        public const string Id = "Id";
        public const string Username = "Username";
        public const string PasswordHash = "PasswordHash";
    }
    // En highscore gemmes som et hash: "highscore:{id}" (id = PlayerId).
    // Hver quiz har et set med id'erne på sine highscores: "highscores:quiz:{quizId}" (bruges til top-listen og nulstilling)
    public static string Highscore(Guid id) => $"highscore:{id}";

    public static string HighscoresForQuiz(Guid quizId) => $"highscores:quiz:{quizId}";

    public static class HighscoreFields
    {
        public const string Id = "Id";
        public const string QuizId = "QuizId";
        public const string CorrectAnswers = "CorrectAnswers";
        public const string TotalQuestions = "TotalQuestions";
        public const string AchievedAt = "AchievedAt";
    }
}
