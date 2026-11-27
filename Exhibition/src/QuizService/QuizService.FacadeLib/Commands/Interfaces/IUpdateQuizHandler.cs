using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateQuizHandler
    {
        // Kaster NotFoundException hvis quizzen ikke findes
        Task HandleAsync(QuizUpdateCommand command);
    }
}
