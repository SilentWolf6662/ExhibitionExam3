using QuizService.FacadeLib.Queries.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.Interfaces
{
    public interface IAnswerOptionQueries
    {
        Task<IReadOnlyList<AnswerOptionDto>> GetAllAsync();

        Task<AnswerOptionDto?> GetAnswerOptionByIdAsync(Guid id);
    }
}
