using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces;

public interface ISetQuizPublishedHandler
{
    // Kaster NotFoundException hvis quizzen ikke findes
    Task HandleAsync(SetQuizPublishedCommand command);
}
