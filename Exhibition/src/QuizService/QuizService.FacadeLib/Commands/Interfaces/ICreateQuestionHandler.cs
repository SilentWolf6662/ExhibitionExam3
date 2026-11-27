using QuizService.FacadeLib.Commands.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Commands.Interfaces
{
    public interface ICreateQuestionHandler
    {
        // Returnerer Id på det nye spørgsmål. Kaster NotFoundException hvis quizzen ikke findes
        Task<Guid> HandleAsync(QuestionCreateCommand command);
    }
}
