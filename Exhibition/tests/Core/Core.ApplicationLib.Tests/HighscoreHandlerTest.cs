using Core.ApplicationLib.Handlers;
using Core.ApplicationLib.Repositories;
using Core.DomainLib.Entities;
using Core.FacadeLib.Commands.DTOs;
using Exhibition.SharedKernelLib.Exceptions;
using Moq;

namespace Core.ApplicationLib.Tests;

// Tester registrering og nulstilling af highscores. Repository er en mock
public class HighscoreHandlerTest
{
    private readonly Mock<IHighscoreRepository> repository = new();
    private readonly Guid playerId = Guid.NewGuid();
    private readonly Guid quizId = Guid.NewGuid();

    private HighscoreRegisterCommand Command(int correct, int total) =>
        new(playerId, quizId, correct, total, DateTime.UtcNow);

    // ---------- Registrer ----------

    // Første gang spilleren bliver færdig, oprettes en ny highscore med spillerens id
    [Fact]
    public async Task Register_Adds_Highscore_First_Time()
    {
        var handler = new RegisterHighscoreHandler(repository.Object);

        var id = await handler.HandleAsync(Command(3, 4));

        Assert.Equal(playerId, id);
        repository.Verify(r => r.AddAsync(It.Is<Highscore>(h =>
            h.Id == playerId && h.QuizId == quizId && h.ScorePercentage == 75)), Times.Once);
        repository.Verify(r => r.UpdateAsync(It.IsAny<Highscore>()), Times.Never);
    }

    // Et bedre resultat ved "Prøv igen" erstatter det gamle
    [Fact]
    public async Task Register_Updates_When_Score_Is_Better()
    {
        var existing = new Highscore(playerId, quizId, 2, 4, DateTime.UtcNow.AddMinutes(-5));
        repository.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync(existing);
        var handler = new RegisterHighscoreHandler(repository.Object);

        await handler.HandleAsync(Command(4, 4));

        Assert.Equal(100, existing.ScorePercentage);
        repository.Verify(r => r.UpdateAsync(existing), Times.Once);
        repository.Verify(r => r.AddAsync(It.IsAny<Highscore>()), Times.Never);
    }

    // Et dårligere eller lige så godt resultat gemmes ikke, så den bedste score bliver stående
    [Theory]
    [InlineData(2, 4)]
    [InlineData(3, 4)]
    public async Task Register_Keeps_Best_Score_When_New_Score_Is_Not_Better(int correct, int total)
    {
        var existing = new Highscore(playerId, quizId, 3, 4, DateTime.UtcNow.AddMinutes(-5));
        repository.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync(existing);
        var handler = new RegisterHighscoreHandler(repository.Object);

        await handler.HandleAsync(Command(correct, total));

        Assert.Equal(75, existing.ScorePercentage);
        repository.Verify(r => r.UpdateAsync(It.IsAny<Highscore>()), Times.Never);
    }

    // Et ugyldigt resultat (flere rigtige end spørgsmål) gemmes ikke
    [Fact]
    public async Task Register_Rejects_Invalid_Score()
    {
        var handler = new RegisterHighscoreHandler(repository.Object);

        await Assert.ThrowsAsync<DomainException>(() => handler.HandleAsync(Command(5, 4)));

        repository.Verify(r => r.AddAsync(It.IsAny<Highscore>()), Times.Never);
    }

    // ---------- Nulstil ----------

    // Nulstilling sletter alle highscores for quizzen
    [Fact]
    public async Task Reset_Deletes_Highscores_For_Quiz()
    {
        var handler = new ResetHighscoresHandler(repository.Object);

        await handler.HandleAsync(new HighscoreResetCommand(quizId));

        repository.Verify(r => r.DeleteByQuizIdAsync(quizId), Times.Once);
    }
}
