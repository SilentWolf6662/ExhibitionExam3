using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IRemoveQuizExhibitionHandler
    {
        // Kaster NotFoundException hvis Quiz ikke findes
        Task HandleAsync(QuizExhibitionCommand command);
    }
}
