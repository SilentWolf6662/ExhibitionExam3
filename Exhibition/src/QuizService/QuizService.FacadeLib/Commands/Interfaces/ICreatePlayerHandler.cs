using QuizService.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ICreatePlayerHandler
    {
        // Returnerer Id på den nye spiller. Kaster NotFoundException hvis quizzen ikke findes
        Task<Guid> HandleAsync(PlayerCreateCommand command);
    }
}
