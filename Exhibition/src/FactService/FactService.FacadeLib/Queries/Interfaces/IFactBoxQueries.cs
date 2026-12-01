using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Queries.Interfaces
{
    public interface IFactBoxQueries
    {
        Task<IReadOnlyList<FactBoxDto>> GetAllAsync();

        Task<FactBoxDto?> GetFactBoxByIdAsync(Guid id);
    }
}
