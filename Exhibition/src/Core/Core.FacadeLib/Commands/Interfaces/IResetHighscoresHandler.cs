using Core.FacadeLib.Commands.DTOs;

public interface IResetHighscoresHandler
{
    // Sletter alle highscores for quizzen
    Task HandleAsync(HighscoreResetCommand command);
}
