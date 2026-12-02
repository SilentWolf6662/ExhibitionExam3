using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    public interface IExhibitionService
    {
        // Hent alle Exhibitions
        Task<IReadOnlyList<ExhibitionResponse>> GetAllExhibitionsAsync();
        
        // Hent en Exhibition efter ID
        Task<ExhibitionResponse> GetExhibitionByIdAsync(Guid exhibitionId);

        // Hent en Exhibition ud fra titlen i URL'en (se Slug). null hvis ingen passer
        Task<ExhibitionResponse?> GetExhibitionBySlugAsync(string slug);
    }
}
