using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs
{
    public record QuizUpdateCommand(Guid id, string Title);
}