using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    // Faktasider og faktabokse til gæsterne (FactService)
    public interface IFactPageService
    {
        // Faktasiderne der vises på udstillingen. Tom liste hvis ingen er tilknyttet
        Task<IReadOnlyList<FactPageResponse>> GetFactPagesForExhibitionAsync(Guid exhibitionId);

        // Hent en faktaside ud fra titlen i URL'en (se Slug). null hvis ingen passer
        Task<FactPageResponse?> GetFactPageBySlugAsync(string slug);

        Task<IReadOnlyList<FactBoxResponse>> GetFactBoxesAsync(Guid factPageId);

        // Faktasidens billeder og videoer
        Task<IReadOnlyList<MediaBoxResponse>> GetMediaBoxesAsync(Guid factPageId);
    }
}
