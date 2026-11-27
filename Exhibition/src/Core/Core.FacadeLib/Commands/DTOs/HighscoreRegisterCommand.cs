using System;
using System.Collections.Generic;
using System.Text;

namespace Core.FacadeLib.Commands.DTOs
{
    public record HighscoreRegisterCommand(Guid PlayerId, Guid QuizId, int CorrectAnswers, int TotalQuestions, DateTime AchievedAt);
}