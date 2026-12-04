namespace QuizService.DomainLib.Entities;

// Data til et nyt spørgsmål. Selve Question oprettes af Quiz
public record NewQuestion(string Context, IReadOnlyList<string> AnswerTexts, int CorrectAnswerIndex, string Explanation);