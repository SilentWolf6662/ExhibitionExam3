using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Queries.Interfaces
{
    public interface IFactPageQueries
    {
        Task<IReadOnlyList<FactPageDto>> GetAllAsync();

        Task<FactPageDto?> GetFactPageByIdAsync(Guid id);

        Task<IReadOnlyList<FactPageDto>> GetFactPagesByExhibitionIdAsync(Guid id);
    }
}
