using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces;

public interface IDiscardQuizChangesHandler
{
    // Kaster NotFoundException hvis quizzen ikke findes, DomainException hvis den aldrig er udgivet
    Task HandleAsync(DiscardQuizChangesCommand command);
}
