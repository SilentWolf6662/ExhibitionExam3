using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.DTOs
{
    public record PlayerDto(Guid Id, Guid QuizId);

    public record PlayerDetailedDto(Guid Id, Guid QuizId, int TotalQuestions, DateTime StartedAt, DateTime FinishedAt);
}
