namespace QuizService.FacadeLib.Commands.DTOs;

// Feedback til gæsten efter et svar: rigtigt/forkert og spørgsmålets korte forklaring
public record PlayerAnswerResultDto(bool IsCorrect, string Explanation);
