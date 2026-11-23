using QuizService.FacadeLib.Queries.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.FacadeLib.Queries.Interfaces
{
    public interface IPlayerQueries
    {
        Task<IReadOnlyList<PlayerDto>> GetAllAsync();

        Task<PlayerDto?> GetPlayerByIdAsync(Guid id);
    }
}
