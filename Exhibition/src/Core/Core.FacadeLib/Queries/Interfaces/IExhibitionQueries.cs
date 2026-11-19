using Core.FacadeLib.Queries.DTOs;

namespace Core.FacadeLib.Queries.Interfaces
{
    public interface IExhibitionQueries
    {
        Task<IReadOnlyList<ExhibitionDto>> GetAllAsync();

        Task<ExhibitionDto?> GetExhibitionByIdAsync(Guid id);
    }
}
