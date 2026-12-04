using System.Net;
using System.Net.Http.Json;
using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Exhibition.Web.Services
{
    public class FactPageService(HttpClient httpClient) : IFactPageService
    {
        public async Task<IReadOnlyList<FactPageResponse>> GetFactPagesForExhibitionAsync(Guid exhibitionId)
        {
            // URL: api/fact-page/exhibition/{exhibitionId}
            using var response = await SendAsync($"api/fact-page/exhibition/{exhibitionId}");

            // API'et kan svare 404, når udstillingen ikke har nogen faktasider
            if (response.StatusCode == HttpStatusCode.NotFound)
                return [];

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IReadOnlyList<FactPageResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize fact pages for exhibition");
        }

        // API'et kan kun slå op på id, så alle faktasider hentes og titlerne sammenlignes
        public async Task<FactPageResponse?> GetFactPageBySlugAsync(string slug) =>
            (await GetAllFactPagesAsync()).FirstOrDefault(p => Slug.From(p.Title) == slug);

        public async Task<IReadOnlyList<FactPageResponse>> GetAllFactPagesAsync()
        {
            using var response = await SendAsync("api/fact-page");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IReadOnlyList<FactPageResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize fact pages");
        }

        public async Task<IReadOnlyList<FactBoxResponse>> GetFactBoxesAsync(Guid factPageId)
        {
            // URL: api/fact-page/{factPageId}/fact-box
            using var response = await SendAsync($"api/fact-page/{factPageId}/fact-box");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IReadOnlyList<FactBoxResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize fact boxes");
        }

        public async Task<IReadOnlyList<MediaBoxResponse>> GetMediaBoxesAsync(Guid factPageId)
        {
            // URL: api/fact-page/{factPageId}/media-box
            using var response = await SendAsync($"api/fact-page/{factPageId}/media-box");
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<IReadOnlyList<MediaBoxResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize media boxes");
        }

        private Task<HttpResponseMessage> SendAsync(string url)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);
            return httpClient.SendAsync(request);
        }
    }
}
