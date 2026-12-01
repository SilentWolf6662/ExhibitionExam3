using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IDeleteQuizHandler
    {
        Task HandleAsync(QuizDeleteCommand command);

    }
}
