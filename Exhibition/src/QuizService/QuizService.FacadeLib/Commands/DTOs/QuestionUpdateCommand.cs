using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs
{
    public record QuestionUpdateCommand(Guid Id, string Context, IEnumerable<string> AnswerTexts, int CorrectAnswerIndex, string Explanation);
}
