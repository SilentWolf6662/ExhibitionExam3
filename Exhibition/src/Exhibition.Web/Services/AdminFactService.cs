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

        // En faktaside skal oprettes med mindst én faktaboks eller medieboks (domæneregel i FactPage.Create)
        public Task<Guid> CreateFactPageAsync(string title, IReadOnlyList<FactBoxCreateRequest> factBoxes, IReadOnlyList<MediaBoxCreateRequest> mediaBoxes) =>
            api.SendAsync<Guid>(HttpMethod.Post, "api/fact-page",
                new FactPageCreateRequest(title, factBoxes.ToList(), mediaBoxes.ToList()));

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

        public Task SetParentAsync(Guid factPageId, Guid? parentFactPageId) =>
            api.SendAsync(HttpMethod.Put, $"api/fact-page/{factPageId}/parent", new FactPageParentRequest(parentFactPageId));

        public Task SetPublishedAsync(Guid factPageId, bool isPublished) =>
            api.SendAsync(HttpMethod.Put, $"api/fact-page/{factPageId}/published", new PublishRequest(isPublished));

        public Task<DraftStatusResponse> GetDraftStatusAsync(Guid factPageId) =>
            api.GetAsync<DraftStatusResponse>($"api/fact-page/{factPageId}/draft-status");

        public Task DiscardChangesAsync(Guid factPageId) =>
            api.SendAsync(HttpMethod.Post, $"api/fact-page/{factPageId}/discard");

        // ---------- Faktabokse ----------

        public Task<IReadOnlyList<FactBoxResponse>> GetFactBoxesAsync(Guid factPageId) =>
            api.GetAsync<IReadOnlyList<FactBoxResponse>>($"api/fact-page/{factPageId}/fact-box");

        public Task<Guid> CreateFactBoxAsync(Guid factPageId, string title, string content) =>
            api.SendAsync<Guid>(HttpMethod.Post, $"api/fact-page/{factPageId}/fact-box", new FactBoxCreateRequest(title, content));

        public Task UpdateFactBoxAsync(Guid factBoxId, string title, string content) =>
            api.SendAsync(HttpMethod.Put, $"api/fact-box/{factBoxId}", new FactBoxUpdateRequest(title, content));

        public Task DeleteFactBoxAsync(Guid factBoxId) =>
            api.SendAsync(HttpMethod.Delete, $"api/fact-box/{factBoxId}");

        // ---------- Mediebokse ----------

        public Task<IReadOnlyList<MediaBoxResponse>> GetMediaBoxesAsync(Guid factPageId) =>
            api.GetAsync<IReadOnlyList<MediaBoxResponse>>($"api/fact-page/{factPageId}/media-box");

        public Task<Guid> CreateMediaBoxAsync(Guid factPageId, string caption, string mediaUrl) =>
            api.SendAsync<Guid>(HttpMethod.Post, $"api/fact-page/{factPageId}/media-box", new MediaBoxCreateRequest(caption, mediaUrl));

        public Task UpdateMediaBoxAsync(Guid mediaBoxId, string caption, string mediaUrl) =>
            api.SendAsync(HttpMethod.Put, $"api/media-box/{mediaBoxId}", new MediaBoxUpdateRequest(caption, mediaUrl));

        public Task DeleteMediaBoxAsync(Guid mediaBoxId) =>
            api.SendAsync(HttpMethod.Delete, $"api/media-box/{mediaBoxId}");
    }
}
