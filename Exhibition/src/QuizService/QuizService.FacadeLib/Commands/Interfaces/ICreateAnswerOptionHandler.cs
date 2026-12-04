using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ICreateAnswerOptionHandler
    {
        // Returnerer Id på den nye svarmulighed
        Task<Guid> HandleAsync(AnswerOptionCreateCommand command);
    }
}
