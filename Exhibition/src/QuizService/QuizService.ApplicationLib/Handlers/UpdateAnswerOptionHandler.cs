using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class UpdateAnswerOptionHandler(IQuestionRepository repository) : IUpdateAnswerOptionHandler
{
    public async Task HandleAsync(AnswerOptionUpdateCommand command)
    {
        var question = await repository.GetByAnswerOptionIdAsync(command.Id)
                       ?? throw new NotFoundException("Svarmuligheden findes ikke");

        // Domænet tjekker reglerne (fx at context er påkrævet)
        question.UpdateAnswerOption(command.Id, command.Context);

        await repository.UpdateAsync(question);
    }
}
