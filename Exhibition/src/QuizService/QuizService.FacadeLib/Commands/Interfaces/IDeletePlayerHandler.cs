using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IDeletePlayerHandler
    {
        Task HandleAsync(PlayerDeleteCommand command);
    }
}
