using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.DTOs
{
    public record QuestionCreateCommand(string Context, IEnumerable<string> AnswerTexts, int CorrectAnswerIndex);
}