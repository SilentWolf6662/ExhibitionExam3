using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.ValueObjects;

namespace Core.DomainLib.Entities;

// Oprettes når QuizService sender en QuizCompletedEvent
public class Highscore
{
    public Guid Id { get; private set; } // Samme som PlayerId, så samme spiller kun står på listen 1 gang
    public Guid QuizId { get; private set; } // Id fra QuizService
    public int CorrectAnswers { get; private set; }
    public int TotalQuestions { get; private set; }
    public DateTime AchievedAt { get; private set; }

    // Samme nummer som spilleren fik i QuizService, da det beregnes ud fra samme Id
    public PlayerNumber PlayerNumber => PlayerNumber.From(Id);

    // "Hvor mange rigtige ud af X i procent", i hele procent
    public int ScorePercentage => CalculatePercentage(CorrectAnswers, TotalQuestions);

    private Highscore() { } // Til EF Core

    public Highscore(Guid playerId, Guid quizId, int correctAnswers, int totalQuestions, DateTime achievedAt)
    {
        if (playerId == Guid.Empty)
            throw new DomainException("Ugyldigt spiller-id");

        if (quizId == Guid.Empty)
            throw new DomainException("Ugyldigt quiz-id");

        ValidateScore(correctAnswers, totalQuestions);

        Id = playerId;
        QuizId = quizId;
        CorrectAnswers = correctAnswers;
        TotalQuestions = totalQuestions;
        AchievedAt = achievedAt;
    }

    // Et nyt forsøg fra samme spiller. Overskriver kun, hvis resultatet er bedre.
    // Returnerer true hvis highscoren blev forbedret
    public bool RegisterScore(int correctAnswers, int totalQuestions, DateTime achievedAt)
    {
        ValidateScore(correctAnswers, totalQuestions);

        // Kun en højere procent tæller. Ved samme resultat beholder den første sin plads
        if (CalculatePercentage(correctAnswers, totalQuestions) <= ScorePercentage)
            return false;

        CorrectAnswers = correctAnswers;
        TotalQuestions = totalQuestions;
        AchievedAt = achievedAt;
        return true;
    }

    // Core stoler ikke blindt på data fra en anden service
    private static void ValidateScore(int correctAnswers, int totalQuestions)
    {
        if (totalQuestions <= 0)
            throw new DomainException("En quiz skal have mindst ét spørgsmål");

        if (correctAnswers < 0 || correctAnswers > totalQuestions)
            throw new DomainException("Antal rigtige skal være mellem 0 og antal spørgsmål");
    }

    // AwayFromZero, så 78,5 bliver til 79 og ikke 78 (C# runder ellers til nærmeste lige tal)
    private static int CalculatePercentage(int correctAnswers, int totalQuestions) =>
        (int)Math.Round(100.0 * correctAnswers / totalQuestions, MidpointRounding.AwayFromZero);
}

