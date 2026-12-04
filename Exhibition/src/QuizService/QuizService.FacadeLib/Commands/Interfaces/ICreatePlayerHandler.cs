using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ICreatePlayerHandler
    {
        // Returnerer Id på den nye spiller. Kaster NotFoundException hvis quizzen ikke findes
        Task<Guid> HandleAsync(PlayerCreateCommand command);
    }
}
