using QuizService.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IRestartPlayerHandler
    {
        // Kaster NotFoundException hvis spilleren eller quizzen ikke findes
        Task HandleAsync(PlayerRestartCommand command);
    }
}
