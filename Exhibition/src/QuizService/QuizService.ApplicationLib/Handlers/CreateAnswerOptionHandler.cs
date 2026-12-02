using Exhibition.SharedKernelLib.Exceptions;
using QuizService.ApplicationLib.Repositories;
using QuizService.FacadeLib.Commands.DTOs;
using QuizService.FacadeLib.Commands.Interfaces;

namespace QuizService.ApplicationLib.Handlers;

// Svarmuligheder ejes af et spørgsmål, så de tilføjes gennem Question
public class CreateAnswerOptionHandler(IQuestionRepository repository) : ICreateAnswerOptionHandler
{
    public async Task<Guid> HandleAsync(AnswerOptionCreateCommand command)
    {
        var question = await repository.GetByIdAsync(command.QuestionId)
                       ?? throw new NotFoundException("Spørgsmålet findes ikke");

        var answerOption = question.AddAnswerOption(command.Context);
        await repository.UpdateAsync(question);

        return answerOption.Id;
    }
}
