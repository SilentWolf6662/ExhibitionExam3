using Shared.Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IExhibitionService
    {
        // Hent alle Exhibitions
        Task<IReadOnlyList<ExhibitionResponse>> GetAllExhibitionsAsync();
        
        // Hent en Exhibition efter ID
        Task<IReadOnlyList<ExhibitionResponse>> GetExhibitionByIdAsync(Guid exhibitionId);
    }
}
