using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateAnswerOptionHandler
    {
        // Kaster NotFoundException hvis svarmuligheden ikke findes
        Task HandleAsync(AnswerOptionUpdateCommand command);
    }
}
