using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.DTOs
{
    public record QuestionDto(Guid Id, string Context, Guid CorrectAnswerId, IReadOnlyList<AnswerOptionDto> AnswerOptions);
}
