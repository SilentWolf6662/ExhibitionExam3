using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IUnlinkQuizFromExhibitionHandler
    {
        // Kaster NotFoundException hvis quizzen ikke findes
        Task HandleAsync(UnlinkQuizFromExhibitionCommand command);
    }
}
