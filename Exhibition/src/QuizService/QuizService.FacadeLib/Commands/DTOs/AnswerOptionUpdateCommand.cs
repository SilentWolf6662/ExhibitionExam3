using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs
{
    public record AnswerOptionUpdateCommand(Guid Id, string Context);
}
