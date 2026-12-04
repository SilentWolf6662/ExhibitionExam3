using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateQuestionHandler
    {
        // Kaster NotFoundException hvis spørgsmålet ikke findes
        Task HandleAsync(QuestionUpdateCommand command);
    }
}
