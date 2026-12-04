using Exhibition.ContractsLib.Events;
using Exhibition.SharedKernelLib.Exceptions;
using Moq;
using QuizService.ApplicationLib.Events;
using QuizService.ApplicationLib.Handlers;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.ApplicationLib.Tests;

// Tester spillere: oprettelse, svar, "Prøv igen" og sletning.
// Repositories og event-publisher (Dapr) er mocks
public class PlayerHandlerTest
{
    private readonly Mock<IPlayerRepository> players = new();
    private readonly Mock<IQuizRepository> quizzes = new();
    private readonly Mock<IEventPublisher> events = new();

    private readonly Quiz quiz;

    public PlayerHandlerTest()
    {
        quiz = TestData.CreateQuiz();
        quizzes.Setup(r => r.GetByIdAsync(quiz.Id)).ReturnsAsync(quiz);
    }

    // Spiller på quizzen, som repository'et kan finde
    private Player StoredPlayer()
    {
        var player = Player.Create(quiz);
        players.Setup(r => r.GetByIdAsync(player.Id)).ReturnsAsync(player);
        return player;
    }

    private CreatePlayerAnswerHandler AnswerHandler() => new(players.Object, quizzes.Object, events.Object);

    private static PlayerAnswerCreateCommand Answer(Player player, Question question, Guid answerOptionId) =>
        new(player.Id, question.Id, answerOptionId);

    // ---------- Opret ----------

    [Fact]
    public async Task CreatePlayer_Saves_Player_For_Quiz()
    {
        var handler = new CreatePlayerHandler(players.Object, quizzes.Object);

        var id = await handler.HandleAsync(new PlayerCreateCommand(quiz.Id));

        players.Verify(r => r.AddAsync(It.Is<Player>(p =>
            p.Id == id && p.QuizId == quiz.Id && p.TotalQuestions == 2)), Times.Once);
    }

    [Fact]
    public async Task CreatePlayer_Throws_NotFound_When_Quiz_Is_Missing()
    {
        var handler = new CreatePlayerHandler(players.Object, quizzes.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new PlayerCreateCommand(Guid.NewGuid())));

        players.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never);
    }

    // ---------- Svar ----------

    // Rigtigt svar giver true og forklaringen, og spilleren gemmes. Ingen event før quizzen er færdig
    [Fact]
    public async Task Answer_Returns_True_And_Explanation_For_Correct_Answer()
    {
        var player = StoredPlayer();
        var question = quiz.Questions[0];

        var result = await AnswerHandler().HandleAsync(Answer(player, question, TestData.CorrectAnswer(question)));

        Assert.True(result.IsCorrect);
        Assert.Equal(TestData.Explanation, result.Explanation);
        Assert.Equal(1, player.CorrectAnswers);
        players.Verify(r => r.UpdateAsync(player), Times.Once);
        events.Verify(e => e.PublishAsync(It.IsAny<string>(), It.IsAny<QuizCompletedEvent>()), Times.Never);
    }

    [Fact]
    public async Task Answer_Returns_False_And_Explanation_For_Wrong_Answer()
    {
        var player = StoredPlayer();
        var question = quiz.Questions[0];

        var result = await AnswerHandler().HandleAsync(Answer(player, question, TestData.WrongAnswer(question)));

        // Forklaringen vises også ved et forkert svar, så gæsten lærer det rigtige
        Assert.False(result.IsCorrect);
        Assert.Equal(TestData.Explanation, result.Explanation);
        Assert.Equal(0, player.CorrectAnswers);
        players.Verify(r => r.UpdateAsync(player), Times.Once);
    }

    // Sidste svar sender "quiz-completed" til Core med resultatet, så highscoren kan registreres
    [Fact]
    public async Task Last_Answer_Publishes_Quiz_Completed_Event()
    {
        var player = StoredPlayer();
        var handler = AnswerHandler();

        await handler.HandleAsync(Answer(player, quiz.Questions[0], TestData.CorrectAnswer(quiz.Questions[0])));
        await handler.HandleAsync(Answer(player, quiz.Questions[1], TestData.WrongAnswer(quiz.Questions[1])));

        Assert.True(player.IsFinished);
        events.Verify(e => e.PublishAsync("quiz-completed", It.Is<QuizCompletedEvent>(ev =>
            ev.PlayerId == player.Id && ev.QuizId == quiz.Id &&
            ev.CorrectAnswers == 1 && ev.TotalQuestions == 2)), Times.Once);
    }

    // Eventet sendes først, når spilleren er gemt, så Core aldrig får et resultat QuizService ikke selv har
    [Fact]
    public async Task Last_Answer_Saves_Player_Before_Publishing_Event()
    {
        var player = StoredPlayer();
        var calls = new List<string>();
        players.Setup(r => r.UpdateAsync(player)).Callback(() => calls.Add("gem")).Returns(Task.CompletedTask);
        events.Setup(e => e.PublishAsync(It.IsAny<string>(), It.IsAny<QuizCompletedEvent>()))
              .Callback(() => calls.Add("event")).Returns(Task.CompletedTask);
        var handler = AnswerHandler();

        await handler.HandleAsync(Answer(player, quiz.Questions[0], TestData.CorrectAnswer(quiz.Questions[0])));
        await handler.HandleAsync(Answer(player, quiz.Questions[1], TestData.CorrectAnswer(quiz.Questions[1])));

        Assert.Equal(["gem", "gem", "event"], calls);
    }

    // Samme spørgsmål kan ikke besvares to gange, og intet gemmes anden gang
    [Fact]
    public async Task Answer_Rejects_Same_Question_Twice()
    {
        var player = StoredPlayer();
        var question = quiz.Questions[0];
        var handler = AnswerHandler();
        await handler.HandleAsync(Answer(player, question, TestData.WrongAnswer(question)));

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(Answer(player, question, TestData.CorrectAnswer(question))));

        Assert.Equal(0, player.CorrectAnswers);
        players.Verify(r => r.UpdateAsync(player), Times.Once);
    }

    [Fact]
    public async Task Answer_Throws_NotFound_When_Player_Is_Missing()
    {
        var question = quiz.Questions[0];

        await Assert.ThrowsAsync<NotFoundException>(() =>
            AnswerHandler().HandleAsync(new PlayerAnswerCreateCommand(Guid.NewGuid(), question.Id, TestData.CorrectAnswer(question))));
    }

    // Forhåndsvisning fra admin-siden: svarene bedømmes, men intet "quiz-completed", så resultatet ikke kommer på highscoren
    [Fact]
    public async Task Preview_Player_Does_Not_Publish_Quiz_Completed()
    {
        var player = Player.Create(quiz, isPreview: true);
        players.Setup(r => r.GetByIdAsync(player.Id)).ReturnsAsync(player);
        var handler = AnswerHandler();

        foreach (var question in quiz.Questions)
            await handler.HandleAsync(Answer(player, question, TestData.CorrectAnswer(question)));

        Assert.True(player.IsFinished);
        Assert.Equal(2, player.CorrectAnswers);
        events.Verify(e => e.PublishAsync(It.IsAny<string>(), It.IsAny<QuizCompletedEvent>()), Times.Never);
    }

    [Fact]
    public async Task CreatePlayer_Saves_Preview_Flag()
    {
        var handler = new CreatePlayerHandler(players.Object, quizzes.Object);

        await handler.HandleAsync(new PlayerCreateCommand(quiz.Id, IsPreview: true));

        players.Verify(r => r.AddAsync(It.Is<Player>(p => p.IsPreview)), Times.Once);
    }

    // ---------- Prøv igen ----------

    // En færdig spiller kan starte forfra med samme id
    [Fact]
    public async Task Restart_Resets_Finished_Player()
    {
        var player = StoredPlayer();
        foreach (var question in quiz.Questions)
            player.Answer(quiz, question.Id, TestData.CorrectAnswer(question));
        var handler = new RestartPlayerHandler(players.Object, quizzes.Object);

        await handler.HandleAsync(new PlayerRestartCommand(player.Id));

        Assert.False(player.IsFinished);
        Assert.Equal(0, player.CorrectAnswers);
        Assert.Empty(player.Answers);
        players.Verify(r => r.UpdateAsync(player), Times.Once);
    }

    // Man kan ikke starte forfra midt i en quiz
    [Fact]
    public async Task Restart_Rejects_Unfinished_Player()
    {
        var player = StoredPlayer();
        var handler = new RestartPlayerHandler(players.Object, quizzes.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new PlayerRestartCommand(player.Id)));

        players.Verify(r => r.UpdateAsync(It.IsAny<Player>()), Times.Never);
    }

    // ---------- Slet ----------

    [Fact]
    public async Task Delete_Deletes_Player()
    {
        var player = StoredPlayer();
        var handler = new DeletePlayerHandler(players.Object);

        await handler.HandleAsync(new PlayerDeleteCommand(player.Id));

        players.Verify(r => r.DeleteAsync(player), Times.Once);
    }

    [Fact]
    public async Task Delete_Throws_NotFound_When_Player_Is_Missing()
    {
        var handler = new DeletePlayerHandler(players.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new PlayerDeleteCommand(Guid.NewGuid())));
    }
}
