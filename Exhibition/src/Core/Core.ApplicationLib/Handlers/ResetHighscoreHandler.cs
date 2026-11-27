using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;

namespace Core.ApplicationLib.Handlers;

// Admin nulstiller highscorelisten for en quiz, fx når quizzen er blevet ændret
public class ResetHighscoresHandler(IHighscoreRepository repository) : IResetHighscoresHandler
{
    public async Task HandleAsync(HighscoreResetCommand command)
    {
        // En tom liste er ikke en fejl: resultatet er det samme, listen er tom bagefter
        await repository.DeleteByQuizIdAsync(command.QuizId);
    }
}

