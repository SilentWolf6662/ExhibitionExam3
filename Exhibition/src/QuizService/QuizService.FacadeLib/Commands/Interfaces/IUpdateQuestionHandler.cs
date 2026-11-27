using QuizService.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateQuestionHandler
    {
        // Kaster NotFoundException hvis spørgsmålet ikke findes
        Task HandleAsync(QuestionUpdateCommand command);
    }
}
