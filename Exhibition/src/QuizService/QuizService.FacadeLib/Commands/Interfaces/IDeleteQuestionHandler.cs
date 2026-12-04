using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IDeleteQuestionHandler
    {
        Task HandleAsync(QuestionDeleteCommand command);

    }
}