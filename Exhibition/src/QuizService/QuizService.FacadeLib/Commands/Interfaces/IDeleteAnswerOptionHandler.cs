using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IDeleteAnswerOptionHandler
    {
        Task HandleAsync(AnswerOptionDeleteCommand command);
    }
}

