using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Queries.Interfaces
{
    public interface IFactBoxQueries
    {
        Task<IReadOnlyList<FactBoxDto>> GetAllAsync();

        Task<FactBoxDto?> GetFactBoxByIdAsync(Guid id);

        // Alle factboxes der hører til én fact page
        Task<IReadOnlyList<FactBoxDto>> GetByFactPageIdAsync(Guid factPageId);
    }
}
