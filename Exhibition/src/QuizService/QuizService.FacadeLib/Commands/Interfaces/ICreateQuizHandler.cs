using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ICreateQuizHandler
    {
        // Returnerer Id på den nye quiz
        Task<Guid> HandleAsync(QuizCreateCommand command);
    }
}
