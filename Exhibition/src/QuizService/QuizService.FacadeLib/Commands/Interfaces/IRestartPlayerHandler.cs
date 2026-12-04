using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IRestartPlayerHandler
    {
        // Kaster NotFoundException hvis spilleren eller quizzen ikke findes
        Task HandleAsync(PlayerRestartCommand command);
    }
}
