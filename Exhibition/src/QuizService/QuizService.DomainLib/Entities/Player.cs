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

    // Forhåndsvisning fra admin-siden: svarene bedømmes som normalt, men resultatet kommer ikke på highscoren
    public bool IsPreview { get; private set; }
    public int CorrectAnswers { get; private set; }

    // "Hvor mange rigtige ud af X i procent"
    // "Hvor mange rigtige ud af X i procent", i hele procent
    public int ScorePercentage =>
        TotalQuestions == 0 ? 0 : (int)Math.Round(100.0 * CorrectAnswers / TotalQuestions, MidpointRounding.AwayFromZero);

    private Player() { } // Til EF Core

    public static Player Create(Quiz quiz, bool isPreview = false)
    {
        var player = new Player(quiz, isPreview);
        return player;
    }

    public Player(Quiz quiz, bool isPreview = false)
    {
        if (!quiz.CanBePlayed)
            throw new DomainException("Quizzen har ingen spørgsmål");

        Id = Guid.NewGuid();
        QuizId = quiz.Id;
        TotalQuestions = quiz.Questions.Count;
        StartedAt = DateTime.UtcNow;
        IsPreview = isPreview;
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

    // "Prøv igen": samme spiller (og nummer) starter forfra.
    // Quizzen gives med, så antallet af spørgsmål passer, hvis quizzen er ændret siden sidst
    public void Restart(Quiz quiz)
    {
        if (quiz.Id != QuizId)
            throw new DomainException("Det er ikke spillerens quiz");

        if (!IsFinished)
            throw new DomainException("Quizzen skal være gennemført, før man kan prøve igen");

        _answers.Clear();
        CorrectAnswers = 0;
        TotalQuestions = quiz.Questions.Count;
        StartedAt = DateTime.UtcNow;
        FinishedAt = null;
    }
}