using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs
{
    public record AnswerOptionCreateCommand(Guid QuestionId, string Context);
}
