using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.ValueObjects;

namespace Core.DomainLib.Entities;

// Oprettes når QuizService sender en QuizCompletedEvent
public class Highscore
{
    public Guid Id { get; private set; } // Samme som PlayerId, så en dublet event ikke giver en ekstra highscore
    public Guid QuizId { get; private set; } // Id fra QuizService
    public int CorrectAnswers { get; private set; }
    public int TotalQuestions { get; private set; }
    public DateTime AchievedAt { get; private set; }

    // Samme nummer som spilleren fik i QuizService, da det beregnes ud fra samme Id
    public PlayerNumber PlayerNumber => PlayerNumber.From(Id);

    // "Hvor mange rigtige ud af X i procent"
    public double ScorePercentage => Math.Round(100.0 * CorrectAnswers / TotalQuestions, 1);

    private Highscore() { } // Til EF Core

    public Highscore(Guid playerId, Guid quizId, int correctAnswers, int totalQuestions, DateTime achievedAt)
    {
        if (playerId == Guid.Empty)
            throw new DomainException("Ugyldigt spiller-id");

        if (quizId == Guid.Empty)
            throw new DomainException("Ugyldigt quiz-id");

        if (totalQuestions <= 0)
            throw new DomainException("En quiz skal have mindst ét spørgsmål");

        // Core stoler ikke blindt på data fra en anden service
        if (correctAnswers < 0 || correctAnswers > totalQuestions)
            throw new DomainException("Antal rigtige skal være mellem 0 og antal spørgsmål");

        Id = playerId;
        QuizId = quizId;
        CorrectAnswers = correctAnswers;
        TotalQuestions = totalQuestions;
        AchievedAt = achievedAt;
    }
}
