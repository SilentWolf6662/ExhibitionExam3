using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class SetQuizPublishedHandler(IQuizRepository repository) : ISetQuizPublishedHandler
{
    public async Task HandleAsync(SetQuizPublishedCommand command)
    {
        var quiz = await repository.GetByIdAsync(command.QuizId)
                       ?? throw new NotFoundException("Quizzen findes ikke");

        if (command.IsPublished)
            quiz.Publish();
        else
            quiz.Unpublish();

        await repository.UpdateAsync(quiz);
    }
}
