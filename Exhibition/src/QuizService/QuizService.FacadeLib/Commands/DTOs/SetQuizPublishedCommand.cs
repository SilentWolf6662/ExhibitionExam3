namespace QuizService.FacadeLib.Commands.DTOs;

// IsPublished = true udgiver (gæsterne ser den), false gør den til en kladde igen
public record SetQuizPublishedCommand(Guid QuizId, bool IsPublished);
