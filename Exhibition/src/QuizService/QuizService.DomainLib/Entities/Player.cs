using Exhibition.SharedKernelLib.Exceptions;

namespace QuizService.DomainLib.Entities;

public class Player
{
    private readonly List<PlayerAnswer> _answers = new();

    public Guid Id { get; private set; }
    public Guid QuizId { get; private set; }
    public string? Nickname { get; private set; } // Valgfri, ingen personlige oplysninger
    public int TotalQuestions { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? FinishedAt { get; private set; }

    public IReadOnlyList<PlayerAnswer> Answers => _answers.AsReadOnly();

    public bool IsFinished => FinishedAt != null;
    public int CorrectAnswers => _answers.Count(a => a.IsCorrect);

    // "Hvor mange rigtige ud af X i procent"
    public double ScorePercentage =>
        TotalQuestions == 0 ? 0 : Math.Round(100.0 * CorrectAnswers / TotalQuestions, 1);

    private Player() { } // Til EF Core

    public Player(Quiz quiz, string? nickname = null)
    {
        if (!quiz.CanBePlayed)
            throw new DomainException("Quizzen har ingen spørgsmål");

        if (nickname?.Trim().Length > 20)
            throw new DomainException("Kaldenavnet må højst være 20 tegn");

        Id = Guid.NewGuid();
        QuizId = quiz.Id;
        TotalQuestions = quiz.QuestionIds.Count;
        Nickname = string.IsNullOrWhiteSpace(nickname) ? null : nickname.Trim();
        StartedAt = DateTime.UtcNow;
    }

    // Quiz og spørgsmål hentes af handleren og gives med, så Player kan tjekke dem
    public PlayerAnswer Answer(Quiz quiz, Question question, Guid answerOptionId)
    {
        if (quiz.Id != QuizId)
            throw new DomainException("Det er ikke spillerens quiz");

        if (!quiz.ContainsQuestion(question.Id))
            throw new DomainException("Spørgsmålet hører ikke til quizzen");

        if (IsFinished)
            throw new DomainException("Quizzen er allerede afsluttet");

        if (_answers.Any(a => a.QuestionId == question.Id))
            throw new DomainException("Spørgsmålet er allerede besvaret");

        if (!question.HasAnswerOption(answerOptionId))
            throw new DomainException("Svaret hører ikke til spørgsmålet");

        var answer = new PlayerAnswer(question.Id, answerOptionId, question.IsCorrect(answerOptionId));
        _answers.Add(answer);

        if (_answers.Count == TotalQuestions)
            FinishedAt = DateTime.UtcNow;

        return answer;
    }
}