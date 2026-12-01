using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class UpdateQuizHandler(IQuizRepository repository) : IUpdateQuizHandler
{
    public async Task HandleAsync(QuizUpdateCommand command)
    {
        var quiz = await repository.GetByIdAsync(command.Id)
                         ?? throw new NotFoundException("Quizzen findes ikke");

        // Domænet tjekker reglerne (fx at titel er påkrævet)
        quiz.Update(command.Title);

        await repository.UpdateAsync(quiz);
    }
}
