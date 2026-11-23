using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.DTOs
{
    public record AnswerOptionDto(Guid Id, Guid QuestionId, string Context);
}
