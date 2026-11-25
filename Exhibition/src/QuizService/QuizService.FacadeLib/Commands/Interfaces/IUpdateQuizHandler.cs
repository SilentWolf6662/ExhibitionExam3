using System;
using System.Collections.Generic;
using System.Text;
using QuizService.FacadeLib.Commands.DTOs;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateQuizHandler
    {
        // Kaster NotFoundException hvis quizzen ikke findes
        Task HandleAsync(QuizUpdateCommand command);
    }
}
