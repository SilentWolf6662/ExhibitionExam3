using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class LinkQuizToExhibitionHandler(IQuizRepository repository) : ILinkQuizToExhibitionHandler
{
    public async Task HandleAsync(LinkQuizToExhibitionCommand command)
    {
        var quiz = await repository.GetByIdAsync(command.QuizId)
                   ?? throw new NotFoundException("Quizzen findes ikke");

        // Domænet afviser tomt id og dobbelt kobling
        quiz.LinkToExhibition(command.ExhibitionId);

        await repository.UpdateAsync(quiz);
    }
}
