using System;
using System.Collections.Generic;
using System.Text;

namespace Core.FacadeLib.Queries.DTOs
{
    // Én linje på highscore-listen
    public record HighscoreDto(string PlayerNumber, double ScorePercentage, int CorrectAnswers, int TotalQuestions, DateTime AchievedAt);
}
