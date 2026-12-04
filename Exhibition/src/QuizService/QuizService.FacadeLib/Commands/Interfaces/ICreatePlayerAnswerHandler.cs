using QuizService.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ICreatePlayerAnswerHandler
    {
        // Returnerer om svaret var rigtigt, og forklaringen gæsten skal se
        Task<PlayerAnswerResultDto> HandleAsync(PlayerAnswerCreateCommand command);
    }
}
