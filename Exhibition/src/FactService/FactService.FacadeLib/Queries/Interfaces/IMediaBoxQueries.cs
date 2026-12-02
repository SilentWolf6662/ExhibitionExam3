using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Queries.Interfaces
{
    public interface IMediaBoxQueries
    {
        Task<IReadOnlyList<MediaBoxDto>> GetAllAsync();

        Task<MediaBoxDto?> GetMediaBoxByIdAsync(Guid id);

        // Alle mediaboxes der hører til én fact page
        Task<IReadOnlyList<MediaBoxDto>> GetByFactPageIdAsync(Guid factPageId);
    }
}
