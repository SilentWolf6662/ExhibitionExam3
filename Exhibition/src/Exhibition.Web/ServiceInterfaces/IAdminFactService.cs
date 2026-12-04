using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web.ServiceInterfaces
{
    // Faktasider med tekstbokse (faktabokse) og billeder/videoer (mediebokse) på admin-siderne (FactService)
    public interface IAdminFactService
    {
        // ---------- Faktasider ----------
        Task<IReadOnlyList<FactPageResponse>> GetAllFactPagesAsync();
        // En faktaside skal oprettes med mindst én faktaboks eller medieboks (domæneregel)
        Task<Guid> CreateFactPageAsync(string title, IReadOnlyList<FactBoxCreateRequest> factBoxes, IReadOnlyList<MediaBoxCreateRequest> mediaBoxes);
        Task UpdateFactPageAsync(Guid factPageId, string title);
        Task DeleteFactPageAsync(Guid factPageId);

        // Viser/skjuler faktasiden på en udstilling
        Task LinkToExhibitionAsync(Guid factPageId, Guid exhibitionId);
        Task UnlinkFromExhibitionAsync(Guid factPageId, Guid exhibitionId);

        // Vælger hvilken fakta-knap (1 eller 2) på udstillingens startside der åbner faktasiden. slot = null fjerner knappen
        Task SetButtonAsync(Guid factPageId, Guid exhibitionId, int? slot, string? text);

        // Gør faktasiden til en underside af en anden faktaside (gæsten vælger den fra forsiden). null = ikke en underside
        Task SetParentAsync(Guid factPageId, Guid? parentFactPageId);

        // true = udgiv (gæsterne ser den), false = gør til kladde
        Task SetPublishedAsync(Guid factPageId, bool isPublished);
        Task<DraftStatusResponse> GetDraftStatusAsync(Guid factPageId);

        // Kasserer de ikke udgivne ændringer (titel og indhold bliver som den udgivne udgave)
        Task DiscardChangesAsync(Guid factPageId);

        // ---------- Faktabokse ----------
        Task<IReadOnlyList<FactBoxResponse>> GetFactBoxesAsync(Guid factPageId);
        Task<Guid> CreateFactBoxAsync(Guid factPageId, string title, string content);
        Task UpdateFactBoxAsync(Guid factBoxId, string title, string content);
        Task DeleteFactBoxAsync(Guid factBoxId);

        // ---------- Mediebokse (billede eller video med tekst) ----------
        Task<IReadOnlyList<MediaBoxResponse>> GetMediaBoxesAsync(Guid factPageId);
        Task<Guid> CreateMediaBoxAsync(Guid factPageId, string caption, string mediaUrl);
        Task UpdateMediaBoxAsync(Guid mediaBoxId, string caption, string mediaUrl);
        Task DeleteMediaBoxAsync(Guid mediaBoxId);
    }
}
