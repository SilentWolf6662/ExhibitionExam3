namespace Core.FacadeLib.Queries.DTOs
{
    // Én linje på highscore-listen
    public record HighscoreDto(string PlayerNumber, int ScorePercentage, int CorrectAnswers, int TotalQuestions, DateTime AchievedAt);
}
