namespace QuizService.FacadeLib.Commands.DTOs;

public record QuestionCreateCommand(Guid QuizId, string Context, IEnumerable<string> AnswerTexts, int CorrectAnswerIndex, string Explanation);