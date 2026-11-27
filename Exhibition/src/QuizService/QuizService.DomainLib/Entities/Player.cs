using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.ValueObjects;

namespace QuizService.DomainLib.Entities;

// En gæsts gennemspilning af en quiz. Ejer sine egne svar, så gæster ikke skriver til det samme
public class Player
{
    public Guid Id { get; private set; }
    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }
    public Guid QuizId { get; private set; }
    public int TotalQuestions { get; private set; }
    public DateTime StartedAt { get; private set; }
    public DateTime? FinishedAt { get; private set; }

    // Vises i stedet for et navn, fx "Spiller 4821". Beregnes ud fra Id, så det ikke skal gemmes
    public PlayerNumber Number => PlayerNumber.From(Id);

    private readonly List<PlayerAnswer> _answers = new();
    public IReadOnlyList<PlayerAnswer> Answers => _answers.AsReadOnly();

    public bool IsFinished => FinishedAt != null; // Færdig når alle spørgsmål er besvaret
    public int CorrectAnswers { get; private set; }

    // "Hvor mange rigtige ud af X i procent"
    public double ScorePercentage =>
        TotalQuestions == 0 ? 0 : Math.Round(100.0 * CorrectAnswers / TotalQuestions, 1);

    private Player() { } // Til EF Core

    public static Player Create(Quiz quiz)
    {
        var player = new Player(quiz);
        return player;
    }

    public Player(Quiz quiz)
    {
        if (!quiz.CanBePlayed)
            throw new DomainException("Quizzen har ingen spørgsmål");

        Id = Guid.NewGuid();
        QuizId = quiz.Id;
        TotalQuestions = quiz.questions.Count;
        StartedAt = DateTime.UtcNow;
    }

    // Quizzen hentes af handleren, og spørgsmålet findes inde i den
    public PlayerAnswer Answer(Quiz quiz, Guid questionId, Guid answerOptionId)
    {
        if (quiz.Id != QuizId)
            throw new DomainException("Det er ikke spillerens quiz");

        // Kaster hvis spørgsmålet ikke hører til quizzen
        var question = quiz.GetQuestion(questionId);
        if (IsFinished)
            throw new DomainException("Quizzen er allerede afsluttet");

        if (_answers.Any(a => a.QuestionId == question.Id))
            throw new DomainException("Spørgsmålet er allerede besvaret");

        if (!question.HasAnswerOption(answerOptionId))
            throw new DomainException("Svaret hører ikke til spørgsmålet");

        var answer = new PlayerAnswer(question.Id, answerOptionId, question.IsCorrect(answerOptionId));
        _answers.Add(answer);

        if (answer.IsCorrect)
            CorrectAnswers++;

        // Sidste svar afslutter spillet
        if (_answers.Count == TotalQuestions)
            FinishedAt = DateTime.UtcNow;

        return answer;
    }
}