using Exhibition.ContractsLib.Content;
using Exhibition.Web.ServiceInterfaces;

namespace Exhibition.Web.Services
{
    public class AdminPageContentService(AdminApi api) : IAdminPageContentService
    {
        private const string WasteHierarchyDraftUrl = PageContentService.WasteHierarchyUrl + "/draft";
        private const string MaterialJourneysDraftUrl = PageContentService.MaterialJourneysUrl + "/draft";

        // ---------- Affaldshierarki ----------

        public Task PublishWasteHierarchyAsync(IReadOnlyList<WasteStepContent> steps) =>
            api.SendAsync(HttpMethod.Put, PageContentService.WasteHierarchyUrl, steps.ToList());

        public Task SaveWasteHierarchyDraftAsync(IReadOnlyList<WasteStepContent> steps) =>
            api.SendAsync(HttpMethod.Put, WasteHierarchyDraftUrl, steps.ToList());

        public async Task<IReadOnlyList<WasteStepContent>?> GetWasteHierarchyDraftAsync() =>
            await api.GetOrNullAsync<List<WasteStepContent>>(WasteHierarchyDraftUrl);

        // ---------- Hvad sker der med...? ----------

        public Task PublishMaterialJourneysAsync(IReadOnlyList<MaterialJourneyContent> journeys) =>
            api.SendAsync(HttpMethod.Put, PageContentService.MaterialJourneysUrl, journeys.ToList());

        public Task SaveMaterialJourneysDraftAsync(IReadOnlyList<MaterialJourneyContent> journeys) =>
            api.SendAsync(HttpMethod.Put, MaterialJourneysDraftUrl, journeys.ToList());

        public async Task<IReadOnlyList<MaterialJourneyContent>?> GetMaterialJourneysDraftAsync() =>
            await api.GetOrNullAsync<List<MaterialJourneyContent>>(MaterialJourneysDraftUrl);

        // ---------- Fælles ----------

        // key: PageContentKeys.WasteHierarchy eller PageContentKeys.MaterialJourneys
        public Task DiscardDraftAsync(string key) =>
            api.SendAsync(HttpMethod.Delete, $"api/page-content/{key}/draft");

        public Task ResetAsync(string key) =>
            api.SendAsync(HttpMethod.Delete, $"api/page-content/{key}");
    }
}
