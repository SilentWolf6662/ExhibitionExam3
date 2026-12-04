using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

public class UpdateQuestionHandler(IQuestionRepository repository) : IUpdateQuestionHandler
{
    public async Task HandleAsync(QuestionUpdateCommand command)
    {
        var question = await repository.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("Spørgsmålet findes ikke");

        // Domænet tjekker reglerne (fx at teksten er påkrævet)
        question.Update(command.Context, command.AnswerTexts, command.CorrectAnswerIndex, command.Explanation);

        await repository.UpdateAsync(question);
    }
}
