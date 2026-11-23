using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class DeleteAnswerOptionHandler(IQuestionRepository repository) : IDeleteAnswerOptionHandler
{
    public async Task HandleAsync(AnswerOptionDeleteCommand command)
    {
        var question = await repository.GetByAnswerOptionIdAsync(command.Id)
                       ?? throw new NotFoundException("Svarmuligheden findes ikke");

        // Domænet afviser sletning af det rigtige svar, eller hvis der så er under 2 svarmuligheder
        question.RemoveAnswerOption(command.Id);

        await repository.UpdateAsync(question);
    }
}
