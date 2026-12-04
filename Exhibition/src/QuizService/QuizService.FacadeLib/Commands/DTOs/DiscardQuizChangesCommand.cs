namespace QuizService.FacadeLib.Commands.DTOs;

// Kasserer kladden, så quizzen igen er som den udgivne udgave
public record DiscardQuizChangesCommand(Guid QuizId);
