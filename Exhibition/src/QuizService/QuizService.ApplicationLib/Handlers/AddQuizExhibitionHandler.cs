using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class AddQuizExhibitionHandler(IQuizRepository repository) : IAddQuizExhibitionHandler
{
    public async Task HandleAsync(QuizExhibitionCommand command)
    {
        var quiz = await repository.GetByIdAsync(command.QuizId)
                   ?? throw new NotFoundException("Quiz findes ikke");

        // Domænet afviser tomt id og dobbelt kobling
        quiz.AddExhibition(command.ExhibitionId);

        await repository.UpdateAsync(quiz);
    }
}
