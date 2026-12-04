using Exhibition.ContractsLib.Content;

namespace Exhibition.Web.ServiceInterfaces
{
    // Retter indholdet på de faste sider fra admin-siderne (FactService). Det udgivne hentes med IPageContentService.
    // Udgiv = skærmene viser det med det samme. Kladde = gemt, men kun admin ser det, indtil det udgives
    public interface IAdminPageContentService
    {
        // ---------- Affaldshierarki ----------
        Task PublishWasteHierarchyAsync(IReadOnlyList<WasteStepContent> steps);
        Task SaveWasteHierarchyDraftAsync(IReadOnlyList<WasteStepContent> steps);
        // null = ingen kladde
        Task<IReadOnlyList<WasteStepContent>?> GetWasteHierarchyDraftAsync();

        // ---------- Hvad sker der med...? ----------
        Task PublishMaterialJourneysAsync(IReadOnlyList<MaterialJourneyContent> journeys);
        Task SaveMaterialJourneysDraftAsync(IReadOnlyList<MaterialJourneyContent> journeys);
        // null = ingen kladde
        Task<IReadOnlyList<MaterialJourneyContent>?> GetMaterialJourneysDraftAsync();

        // ---------- Fælles. key: PageContentKeys.WasteHierarchy eller PageContentKeys.MaterialJourneys ----------

        // Sletter kladden. Det udgivne er uændret
        Task DiscardDraftAsync(string key);

        // Sletter både det udgivne og kladden, så siden viser standard-indholdet igen
        Task ResetAsync(string key);
    }
}
