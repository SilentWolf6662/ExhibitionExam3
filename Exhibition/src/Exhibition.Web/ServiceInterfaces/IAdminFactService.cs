using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    // Faktasider og faktabokse på admin-siderne (FactService). Medieboksene er ikke med endnu
    public interface IAdminFactService
    {
        // ---------- Faktasider ----------
        Task<IReadOnlyList<FactPageResponse>> GetAllFactPagesAsync();
        // En faktaside skal oprettes med mindst én faktaboks (domæneregel)
        Task<Guid> CreateFactPageAsync(string title, IReadOnlyList<FactBoxCreateRequest> factBoxes);
        Task UpdateFactPageAsync(Guid factPageId, string title);
        Task DeleteFactPageAsync(Guid factPageId);

        // Viser/skjuler faktasiden på en udstilling
        Task LinkToExhibitionAsync(Guid factPageId, Guid exhibitionId);
        Task UnlinkFromExhibitionAsync(Guid factPageId, Guid exhibitionId);

        // Vælger hvilken fakta-knap (1 eller 2) på udstillingens startside der åbner faktasiden. slot = null fjerner knappen
        Task SetButtonAsync(Guid factPageId, Guid exhibitionId, int? slot, string? text);

        // ---------- Faktabokse ----------
        Task<IReadOnlyList<FactBoxResponse>> GetFactBoxesAsync(Guid factPageId);
        Task<Guid> CreateFactBoxAsync(Guid factPageId, string title, string content);
        Task UpdateFactBoxAsync(Guid factBoxId, string title, string content);
        Task DeleteFactBoxAsync(Guid factBoxId);
    }
}
