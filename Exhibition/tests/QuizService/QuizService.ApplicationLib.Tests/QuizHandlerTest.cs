using Exhibition.SharedKernelLib.Exceptions;
using Moq;
using QuizService.ApplicationLib.Handlers;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.ApplicationLib.Tests;

// Tester oprettelse, ændring, sletning og kobling af quizzer. Repository er en mock
public class QuizHandlerTest
{
    private readonly Mock<IQuizRepository> repository = new();

    // Quizzen hentes fra repository'et, ligesom den ville blive fra databasen
    private Quiz StoredQuiz()
    {
        var quiz = TestData.CreateQuiz();
        repository.Setup(r => r.GetByIdAsync(quiz.Id)).ReturnsAsync(quiz);
        return quiz;
    }

    // ---------- Opret ----------

    // Quizzen gemmes med sine spørgsmål
    [Fact]
    public async Task Create_Saves_Quiz_With_Questions()
    {
        var handler = new CreateQuizHandler(repository.Object);

        var id = await handler.HandleAsync(new QuizCreateCommand("Sortering",
            [TestData.NewQuestionDto(), TestData.NewQuestionDto("Hvor skal glas hen?")]));

        Assert.NotEqual(Guid.Empty, id);
        repository.Verify(r => r.AddAsync(It.Is<Quiz>(q =>
            q.Id == id && q.Title == "Sortering" && q.Questions.Count == 2)), Times.Once);
    }

    // En quiz skal have mindst 2 spørgsmål
    [Fact]
    public async Task Create_Rejects_Quiz_With_Too_Few_Questions()
    {
        var handler = new CreateQuizHandler(repository.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new QuizCreateCommand("Sortering", [TestData.NewQuestionDto()])));

        repository.Verify(r => r.AddAsync(It.IsAny<Quiz>()), Times.Never);
    }

    // ---------- Ændr ----------

    [Fact]
    public async Task Update_Changes_Title_And_Saves()
    {
        var quiz = StoredQuiz();
        var handler = new UpdateQuizHandler(repository.Object);

        await handler.HandleAsync(new QuizUpdateCommand(quiz.Id, "Ny titel"));

        Assert.Equal("Ny titel", quiz.Title);
        repository.Verify(r => r.UpdateAsync(quiz), Times.Once);
    }

    [Fact]
    public async Task Update_Throws_NotFound_When_Quiz_Is_Missing()
    {
        var handler = new UpdateQuizHandler(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new QuizUpdateCommand(Guid.NewGuid(), "Titel")));

        repository.Verify(r => r.UpdateAsync(It.IsAny<Quiz>()), Times.Never);
    }

    // ---------- Slet ----------

    [Fact]
    public async Task Delete_Deletes_Quiz()
    {
        var quiz = StoredQuiz();
        var handler = new DeleteQuizHandler(repository.Object);

        await handler.HandleAsync(new QuizDeleteCommand(quiz.Id));

        repository.Verify(r => r.DeleteAsync(quiz), Times.Once);
    }

    [Fact]
    public async Task Delete_Throws_NotFound_When_Quiz_Is_Missing()
    {
        var handler = new DeleteQuizHandler(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new QuizDeleteCommand(Guid.NewGuid())));

        repository.Verify(r => r.DeleteAsync(It.IsAny<Quiz>()), Times.Never);
    }

    // ---------- Kobling til udstilling ----------

    [Fact]
    public async Task Link_Links_Quiz_To_Exhibition_And_Saves()
    {
        var quiz = StoredQuiz();
        var exhibitionId = Guid.NewGuid();
        var handler = new LinkQuizToExhibitionHandler(repository.Object);

        await handler.HandleAsync(new LinkQuizToExhibitionCommand(quiz.Id, exhibitionId));

        Assert.True(quiz.IsLinkedTo(exhibitionId));
        repository.Verify(r => r.UpdateAsync(quiz), Times.Once);
    }

    // Samme kobling to gange afvises, og intet gemmes
    [Fact]
    public async Task Link_Rejects_Same_Exhibition_Twice()
    {
        var quiz = StoredQuiz();
        var exhibitionId = Guid.NewGuid();
        quiz.LinkToExhibition(exhibitionId);
        var handler = new LinkQuizToExhibitionHandler(repository.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new LinkQuizToExhibitionCommand(quiz.Id, exhibitionId)));

        repository.Verify(r => r.UpdateAsync(It.IsAny<Quiz>()), Times.Never);
    }

    [Fact]
    public async Task Link_Throws_NotFound_When_Quiz_Is_Missing()
    {
        var handler = new LinkQuizToExhibitionHandler(repository.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new LinkQuizToExhibitionCommand(Guid.NewGuid(), Guid.NewGuid())));
    }

    [Fact]
    public async Task Unlink_Removes_Link_And_Saves()
    {
        var quiz = StoredQuiz();
        var exhibitionId = Guid.NewGuid();
        quiz.LinkToExhibition(exhibitionId);
        var handler = new UnlinkQuizFromExhibitionHandler(repository.Object);

        await handler.HandleAsync(new UnlinkQuizFromExhibitionCommand(quiz.Id, exhibitionId));

        Assert.False(quiz.IsLinkedTo(exhibitionId));
        repository.Verify(r => r.UpdateAsync(quiz), Times.Once);
    }

    // En kobling der ikke findes, kan ikke fjernes
    [Fact]
    public async Task Unlink_Rejects_When_Not_Linked()
    {
        var quiz = StoredQuiz();
        var handler = new UnlinkQuizFromExhibitionHandler(repository.Object);

        await Assert.ThrowsAsync<DomainException>(() =>
            handler.HandleAsync(new UnlinkQuizFromExhibitionCommand(quiz.Id, Guid.NewGuid())));

        repository.Verify(r => r.UpdateAsync(It.IsAny<Quiz>()), Times.Never);
    }
}
