namespace Exhibition.ContractsLib.Responses;

// Én linje på highscore-listen, som Core.Api sender den
public record HighscoreResponse(string PlayerNumber, int ScorePercentage, int CorrectAnswers, int TotalQuestions, DateTime AchievedAt);