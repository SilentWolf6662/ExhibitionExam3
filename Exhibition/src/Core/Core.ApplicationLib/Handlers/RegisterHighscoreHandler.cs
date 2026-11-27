using Core.ApplicationLib.Repositories;
using Core.DomainLib.Entities;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;

namespace Core.ApplicationLib.Handlers;

public class RegisterHighscoreHandler(IHighscoreRepository repository) : IRegisterHighscoresHandler
{
    public async Task<Guid> HandleAsync(HighscoreRegisterCommand command)
    {
        var highscore = await repository.GetByIdAsync(command.PlayerId);

        // Første gang spilleren bliver færdig: ny highscore
        if (highscore is null)
        {
            highscore = new Highscore(command.PlayerId, command.QuizId, command.CorrectAnswers, command.TotalQuestions, command.AchievedAt);
            await repository.AddAsync(highscore);
            return highscore.Id;
        }

        // Spilleren har prøvet igen: gem kun hvis resultatet er bedre
        if (highscore.RegisterScore(command.CorrectAnswers, command.TotalQuestions, command.AchievedAt))
            await repository.UpdateAsync(highscore);

        return highscore.Id;
    }
}
