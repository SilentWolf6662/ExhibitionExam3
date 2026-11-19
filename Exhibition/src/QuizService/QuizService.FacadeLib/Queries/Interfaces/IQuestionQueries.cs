using QuizService.FacadeLib.Queries.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.Interfaces
{
    public interface IQuestionQueries
    {
        Task<IReadOnlyList<QuestionDto>> GetAllAsync();

        Task<QuestionDto?> GetQuestionByIdAsync(Guid id);
    }
}
