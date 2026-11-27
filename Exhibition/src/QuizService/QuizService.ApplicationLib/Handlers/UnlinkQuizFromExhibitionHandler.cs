using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class UnlinkQuizFromExhibitionHandler(IQuizRepository repository) : IUnlinkQuizFromExhibitionHandler
{
    public async Task HandleAsync(UnlinkQuizFromExhibitionCommand command)
    {
        var quiz = await repository.GetByIdAsync(command.QuizId)
                   ?? throw new NotFoundException("Quizzen findes ikke");

        // Domænet afviser hvis quizzen ikke er koblet til udstillingen
        quiz.UnlinkFromExhibition(command.ExhibitionId);

        await repository.UpdateAsync(quiz);
    }
}
