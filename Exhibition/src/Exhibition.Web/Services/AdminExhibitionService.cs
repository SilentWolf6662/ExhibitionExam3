using Exhibition.ContractsLib.Requests;
using Exhibition.Web.ServiceInterfaces;

namespace Exhibition.Web.Services
{
    public class AdminExhibitionService(AdminApi api) : IAdminExhibitionService
    {
        public Task<Guid> CreateAsync(string title, string? description) =>
            api.SendAsync<Guid>(HttpMethod.Post, "api/exhibition", new ExhibitionCreateRequest(title, description));

        public Task UpdateAsync(Guid exhibitionId, string title, string? description) =>
            api.SendAsync(HttpMethod.Put, $"api/exhibition/{exhibitionId}", new ExhibitionUpdateRequest(title, description));

        public Task DeleteAsync(Guid exhibitionId) =>
            api.SendAsync(HttpMethod.Delete, $"api/exhibition/{exhibitionId}");

        public Task SetThemeAsync(Guid exhibitionId, string theme) =>
            api.SendAsync(HttpMethod.Put, $"api/exhibition/{exhibitionId}/theme", new ExhibitionThemeRequest(theme));
    }
}
