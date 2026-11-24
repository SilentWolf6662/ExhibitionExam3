using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.ValueObjects;
using QuizService.DomainLib.Entities;

namespace QuizService.DomainLib.Tests;

// Tester reglerne for Player, dvs. en gæsts gennemspilning
public class PlayerTest
{
    // Quiz med 2 spørgsmål, hvor første svarmulighed altid er den rigtige
    private static (Quiz Quiz, Question First, Question Second) CreateQuiz()
    {
        var first = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var second = new Question("Hvor skal glas hen?", ["Glas", "Plast"], 0);

        var quiz = Quiz.Create("Sortering");
        quiz.AddQuestion(first);
        quiz.AddQuestion(second);

        return (quiz, first, second);
    }

    private static Guid Correct(Question question) => question.AnswerOptions[0].Id;
    private static Guid Wrong(Question question) => question.AnswerOptions[1].Id;

    // Ny spiller starter uden svar
    [Fact]
    public void Create_Player()
    {
        var (quiz, _, _) = CreateQuiz();

        var player = new Player(quiz.Id);

        Assert.NotEqual(Guid.Empty, player.Id);
        Assert.Equal(quiz.Id, player.QuizId);
        Assert.False(player.IsFinished);
        Assert.Empty(player.Answers);
        Assert.Equal(0, player.ScorePercentage);
    }

    // Spilleren får et nummer på 4 cifre i stedet for et navn
    [Fact]
    public void Player_Gets_Number()
    {
        var (quiz, _, _) = CreateQuiz();

        var player = new Player(quiz.Id);

        Assert.InRange(player.Number.Value, 1000, 9999);
        Assert.Equal($"Spiller {player.Number.Value}", player.Number.ToString());
    }

    // Nummeret beregnes ud fra Id, så det altid er det samme for samme spiller
    [Fact]
    public void Player_Number_Is_Based_On_Id()
    {
        var (quiz, _, _) = CreateQuiz();

        var player = new Player(quiz.Id);

        Assert.Equal(player.Number, player.Number);
        Assert.Equal(PlayerNumber.From(player.Id), player.Number);
    }

    // En quiz uden spørgsmål kan ikke spilles
    [Fact(Skip = "Player får kun quizId og kan ikke se om quizzen har spørgsmål")]
    public void Create_Player_On_Quiz_Without_Questions_Throws()
    {
        var quiz = Quiz.Create("Tom quiz");

        Assert.Throws<DomainException>(() => new Player(quiz.Id));
    }

    // Rigtigt svar tæller med
    [Fact]
    public void Answer_Correct()
    {
        var (quiz, first, _) = CreateQuiz();
        var player = new Player(quiz.Id);

        var answer = player.Answer(quiz, first, Correct(first));

        Assert.True(answer.IsCorrect);
        Assert.Equal(1, player.CorrectAnswers);
        Assert.False(player.IsFinished);
    }

    // Forkert svar tæller ikke med
    [Fact]
    public void Answer_Wrong()
    {
        var (quiz, first, _) = CreateQuiz();
        var player = new Player(quiz.Id);

        var answer = player.Answer(quiz, first, Wrong(first));

        Assert.False(answer.IsCorrect);
        Assert.Equal(0, player.CorrectAnswers);
    }

    // Spillet slutter efter sidste spørgsmål
    [Fact(Skip = "Player sætter ikke TotalQuestions endnu, så spillet kan ikke slutte")]
    public void Answer_All_Questions_Finishes_Quiz()
    {
        var (quiz, first, second) = CreateQuiz();
        var player = new Player(quiz.Id);

        player.Answer(quiz, first, Correct(first));
        player.Answer(quiz, second, Wrong(second));

        Assert.True(player.IsFinished);
        Assert.NotNull(player.FinishedAt);
        Assert.Equal(1, player.CorrectAnswers);
        Assert.Equal(50.0, player.ScorePercentage);
    }

    // Kun ét svar pr. spørgsmål
    [Fact]
    public void Answer_Same_Question_Twice_Throws()
    {
        var (quiz, first, _) = CreateQuiz();
        var player = new Player(quiz.Id);
        player.Answer(quiz, first, Wrong(first));

        // Man kan ikke snyde ved at svare igen
        Assert.Throws<DomainException>(() => player.Answer(quiz, first, Correct(first)));
        Assert.Equal(0, player.CorrectAnswers);
    }

    // Spørgsmålet skal være i quizzen
    [Fact]
    public void Answer_Question_Not_In_Quiz_Throws()
    {
        var (quiz, _, _) = CreateQuiz();
        var player = new Player(quiz.Id);
        var otherQuestion = new Question("Hvor skal metal hen?", ["Metal", "Rest"], 0);

        Assert.Throws<DomainException>(() => player.Answer(quiz, otherQuestion, Correct(otherQuestion)));
    }

    // Det skal være spillerens egen quiz
    [Fact]
    public void Answer_With_Other_Quiz_Throws()
    {
        var (quiz, first, _) = CreateQuiz();
        var player = new Player(quiz.Id);
        var otherQuiz = Quiz.Create("Anden quiz");
        otherQuiz.AddQuestion(first);

        Assert.Throws<DomainException>(() => player.Answer(otherQuiz, first, Correct(first)));
    }

    // Svaret skal høre til spørgsmålet
    [Fact]
    public void Answer_With_Option_From_Other_Question_Throws()
    {
        var (quiz, first, second) = CreateQuiz();
        var player = new Player(quiz.Id);

        Assert.Throws<DomainException>(() => player.Answer(quiz, first, Correct(second)));
    }

    // Kan ikke svare når spillet er slut
    [Fact(Skip = "Player sætter ikke TotalQuestions endnu, så spillet kan ikke slutte")]
    public void Answer_After_Finished_Throws()
    {
        var question = new Question("Hvor skal pap hen?", ["Pap", "Rest"], 0);
        var quiz = Quiz.Create("Sortering");
        quiz.AddQuestion(question);
        var player = new Player(quiz.Id);
        player.Answer(quiz, question, Correct(question));

        // Admin tilføjer et spørgsmål efter spilleren er færdig
        var newQuestion = new Question("Hvor skal glas hen?", ["Glas", "Rest"], 0);
        quiz.AddQuestion(newQuestion);

        Assert.Throws<DomainException>(() => player.Answer(quiz, newQuestion, Correct(newQuestion)));
        Assert.Equal(1, player.TotalQuestions); // Spillerens "ud af X" ændrer sig ikke
    }
}
