using Core.FacadeLib.Queries.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Core.FacadeLib.Queries.Interfaces
{
    public interface IHighscoreQueries
    {
        Task<IReadOnlyList<HighscoreDto>> GetTopForQuizAsync(Guid quizId, int count);

        Task<HighscoreDto?> GetByIdAsync(Guid id);
    }
}