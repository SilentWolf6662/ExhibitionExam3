using QuizService.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateAnswerOptionHandler
    {
        // Kaster NotFoundException hvis svarmuligheden ikke findes
        Task HandleAsync(AnswerOptionUpdateCommand command);
    }
}
