using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs
{
    public record PlayerAnswerCreateCommand(Guid PlayerId, Guid QuestionId, Guid AnswerOptionId);
}
