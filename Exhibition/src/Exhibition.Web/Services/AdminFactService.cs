using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;

namespace Exhibition.Web.Services
{
    public class AdminFactService(AdminApi api) : IAdminFactService
    {
        // ---------- Faktasider ----------

        public Task<IReadOnlyList<FactPageResponse>> GetAllFactPagesAsync() =>
            api.GetAsync<IReadOnlyList<FactPageResponse>>("api/fact-page");

        // En faktaside skal oprettes med mindst én faktaboks (domæneregel i FactPage.Create)
        public Task<Guid> CreateFactPageAsync(string title, IReadOnlyList<FactBoxCreateRequest> factBoxes) =>
            api.SendAsync<Guid>(HttpMethod.Post, "api/fact-page",
                new FactPageCreateRequest(title, factBoxes.ToList(), []));

        public Task UpdateFactPageAsync(Guid factPageId, string title) =>
            api.SendAsync(HttpMethod.Put, $"api/fact-page/{factPageId}", new FactPageUpdateRequest(title));

        public Task DeleteFactPageAsync(Guid factPageId) =>
            api.SendAsync(HttpMethod.Delete, $"api/fact-page/{factPageId}");

        public Task LinkToExhibitionAsync(Guid factPageId, Guid exhibitionId) =>
            api.SendAsync(HttpMethod.Post, $"api/fact-page/{factPageId}/exhibition/{exhibitionId}");

        public Task UnlinkFromExhibitionAsync(Guid factPageId, Guid exhibitionId) =>
            api.SendAsync(HttpMethod.Delete, $"api/fact-page/{factPageId}/exhibition/{exhibitionId}");

        public Task SetButtonAsync(Guid factPageId, Guid exhibitionId, int? slot, string? text) =>
            api.SendAsync(HttpMethod.Put, $"api/fact-page/{factPageId}/exhibition/{exhibitionId}/button",
                new FactPageButtonRequest(slot, text));

        // ---------- Faktabokse ----------

        public Task<IReadOnlyList<FactBoxResponse>> GetFactBoxesAsync(Guid factPageId) =>
            api.GetAsync<IReadOnlyList<FactBoxResponse>>($"api/fact-page/{factPageId}/fact-box");

        public Task<Guid> CreateFactBoxAsync(Guid factPageId, string title, string content) =>
            api.SendAsync<Guid>(HttpMethod.Post, $"api/fact-page/{factPageId}/fact-box", new FactBoxCreateRequest(title, content));

        public Task UpdateFactBoxAsync(Guid factBoxId, string title, string content) =>
            api.SendAsync(HttpMethod.Put, $"api/fact-box/{factBoxId}", new FactBoxUpdateRequest(title, content));

        public Task DeleteFactBoxAsync(Guid factBoxId) =>
            api.SendAsync(HttpMethod.Delete, $"api/fact-box/{factBoxId}");
    }
}
