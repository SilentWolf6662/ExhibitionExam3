using QuizService.FacadeLib.Queries.DTOs;

namespace QuizService.FacadeLib.Queries.Interfaces
{
    public interface IPlayerQueries
    {
        Task<IReadOnlyList<PlayerDto>> GetAllAsync();

        Task<PlayerDto?> GetPlayerByIdAsync(Guid id);
    }
}
