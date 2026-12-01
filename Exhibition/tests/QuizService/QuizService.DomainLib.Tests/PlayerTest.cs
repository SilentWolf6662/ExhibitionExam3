using Exhibition.SharedKernelLib.Exceptions;
using Exhibition.SharedKernelLib.ValueObjects;
using QuizService.DomainLib.Entities;
using static QuizService.DomainLib.Tests.TestData;

namespace QuizService.DomainLib.Tests;

// Tester reglerne for Player, dvs. en gæsts gennemspilning
public class PlayerTest
{
    // Quiz med 2 spørgsmål, hvor første svarmulighed altid er den rigtige
    private static (Quiz Quiz, Question First, Question Second) Setup()
    {
        var quiz = CreateQuiz();
        return (quiz, quiz.Questions[0], quiz.Questions[1]);
    }

    private static Guid Correct(Question question) => question.AnswerOptions[0].Id;
    private static Guid Wrong(Question question) => question.AnswerOptions[1].Id;

    // Ny spiller starter uden svar
    [Fact]
    public void Create_Player()
    {
        var (quiz, _, _) = Setup();

        var player = new Player(quiz);

        Assert.NotEqual(Guid.Empty, player.Id);
        Assert.Equal(quiz.Id, player.QuizId);
        Assert.Equal(2, player.TotalQuestions);
        Assert.False(player.IsFinished);
        Assert.Empty(player.Answers);
        Assert.Equal(0, player.ScorePercentage);
    }

    // Spilleren får et nummer på 4 cifre i stedet for et navn
    [Fact]
    public void Player_Gets_Number()
    {
        var (quiz, _, _) = Setup();

        var player = new Player(quiz);

        Assert.InRange(player.Number.Value, 1000, 9999);
        Assert.Equal($"Spiller {player.Number.Value}", player.Number.ToString());
    }

    // Nummeret beregnes ud fra Id, så det altid er det samme for samme spiller
    [Fact]
    public void Player_Number_Is_Based_On_Id()
    {
        var (quiz, _, _) = Setup();

        var player = new Player(quiz);

        Assert.Equal(PlayerNumber.From(player.Id), player.Number);
    }

    // Rigtigt svar tæller med
    [Fact]
    public void Answer_Correct()
    {
        var (quiz, first, _) = Setup();
        var player = new Player(quiz);

        var answer = player.Answer(quiz, first.Id, Correct(first));

        Assert.True(answer.IsCorrect);
        Assert.Equal(1, player.CorrectAnswers);
        Assert.False(player.IsFinished);
    }

    // Forkert svar tæller ikke med
    [Fact]
    public void Answer_Wrong()
    {
        var (quiz, first, _) = Setup();
        var player = new Player(quiz);

        var answer = player.Answer(quiz, first.Id, Wrong(first));

        Assert.False(answer.IsCorrect);
        Assert.Equal(0, player.CorrectAnswers);
    }

    // Spillet slutter efter sidste spørgsmål
    [Fact]
    public void Answer_All_Questions_Finishes_Quiz()
    {
        var (quiz, first, second) = Setup();
        var player = new Player(quiz);

        player.Answer(quiz, first.Id, Correct(first));
        player.Answer(quiz, second.Id, Wrong(second));

        Assert.True(player.IsFinished);
        Assert.NotNull(player.FinishedAt);
        Assert.Equal(1, player.CorrectAnswers);
        Assert.Equal(50.0, player.ScorePercentage);
    }

    // Kun ét svar pr. spørgsmål
    [Fact]
    public void Answer_Same_Question_Twice_Throws()
    {
        var (quiz, first, _) = Setup();
        var player = new Player(quiz);
        player.Answer(quiz, first.Id, Wrong(first));

        // Man kan ikke snyde ved at svare igen
        Assert.Throws<DomainException>(() => player.Answer(quiz, first.Id, Correct(first)));
        Assert.Equal(0, player.CorrectAnswers);
    }

    // Spørgsmålet skal være i quizzen
    [Fact]
    public void Answer_Question_Not_In_Quiz_Throws()
    {
        var (quiz, _, _) = Setup();
        var player = new Player(quiz);
        var otherQuestion = CreateQuestion("Hvor skal metal hen?", ["Metal", "Rest"], 0);

        Assert.Throws<DomainException>(() => player.Answer(quiz, otherQuestion.Id, Correct(otherQuestion)));
    }

    // Det skal være spillerens egen quiz
    [Fact]
    public void Answer_With_Other_Quiz_Throws()
    {
        var (quiz, first, _) = Setup();
        var player = new Player(quiz);
        var otherQuiz = CreateQuiz("Anden quiz");

        Assert.Throws<DomainException>(() => player.Answer(otherQuiz, otherQuiz.Questions[0].Id, Correct(first)));
    }

    // Svaret skal høre til spørgsmålet
    [Fact]
    public void Answer_With_Option_From_Other_Question_Throws()
    {
        var (quiz, first, second) = Setup();
        var player = new Player(quiz);

        Assert.Throws<DomainException>(() => player.Answer(quiz, first.Id, Correct(second)));
    }

    // Kan ikke svare når spillet er slut
    [Fact]
    public void Answer_After_Finished_Throws()
    {
        var (quiz, first, second) = Setup();
        var player = new Player(quiz);
        player.Answer(quiz, first.Id, Correct(first));
        player.Answer(quiz, second.Id, Correct(second));

        // Admin tilføjer et spørgsmål efter spilleren er færdig
        var newQuestion = quiz.AddQuestion(NewQuestionData("Hvor skal metal hen?", "Metal", "Rest"));

        Assert.Throws<DomainException>(() => player.Answer(quiz, newQuestion.Id, Correct(newQuestion)));
        Assert.Equal(2, player.TotalQuestions); // Spillerens "ud af X" ændrer sig ikke
    }
}
