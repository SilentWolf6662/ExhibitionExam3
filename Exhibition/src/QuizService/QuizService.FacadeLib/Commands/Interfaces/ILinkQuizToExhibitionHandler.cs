using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ILinkQuizToExhibitionHandler
    {
        // Kaster NotFoundException hvis Quiz ikke findes
        Task HandleAsync(LinkQuizToExhibitionCommand command);
    }
}
