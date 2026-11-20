using QuizService.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ICreateAnswerOptionHandler
    {
        // Returnerer Id på den nye svarmulighed
        Task<Guid> HandleAsync(AnswerOptionCreateCommand command);
    }
}
