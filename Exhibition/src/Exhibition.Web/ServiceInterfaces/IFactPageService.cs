using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    // Faktasider og faktabokse til gæsterne (FactService)
    public interface IFactPageService
    {
        // Faktasiderne der vises på udstillingen. Tom liste hvis ingen er tilknyttet
        Task<IReadOnlyList<FactPageResponse>> GetFactPagesForExhibitionAsync(Guid exhibitionId);

        // Alle faktasider, fx til at finde en sides undersider og forside
        Task<IReadOnlyList<FactPageResponse>> GetAllFactPagesAsync();

        Task<IReadOnlyList<FactBoxResponse>> GetFactBoxesAsync(Guid factPageId);

        // Faktasidens billeder og videoer
        Task<IReadOnlyList<MediaBoxResponse>> GetMediaBoxesAsync(Guid factPageId);
    }
}
