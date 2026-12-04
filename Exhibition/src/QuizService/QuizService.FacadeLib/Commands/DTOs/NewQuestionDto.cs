namespace QuizService.FacadeLib.Commands.DTOs;

public record NewQuestionDto(string Context, IEnumerable<string> AnswerTexts, int CorrectAnswerIndex, string Explanation);