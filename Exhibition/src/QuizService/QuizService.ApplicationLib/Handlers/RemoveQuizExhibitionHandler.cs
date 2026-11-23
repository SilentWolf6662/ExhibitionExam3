using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class RemoveQuizExhibitionHandler(IQuizRepository repository) : IRemoveQuizExhibitionHandler
{
    public async Task HandleAsync(QuizExhibitionCommand command)
    {
        var quiz = await repository.GetByIdAsync(command.QuizId)
                   ?? throw new NotFoundException("Quiz findes ikke");

        // Domænet afviser hvis quizzen ikke er koblet til udstillingen
        quiz.RemoveExhibition(command.ExhibitionId);

        await repository.UpdateAsync(quiz);
    }
}
