using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Exhibition.ContractsLib.Content;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Exhibition.Web.Services
{
    public class PageContentService(HttpClient httpClient) : IPageContentService
    {
        public const string WasteHierarchyUrl = $"api/page-content/{PageContentKeys.WasteHierarchy}";
        public const string MaterialJourneysUrl = $"api/page-content/{PageContentKeys.MaterialJourneys}";

        public async Task<IReadOnlyList<WasteStep>> GetWasteHierarchyAsync()
        {
            try
            {
                var published = await GetPublishedWasteHierarchyAsync();

                // Siden er bygget til fem trin. Passer det udgivne ikke, vises standard-trinnene
                return published is { Count: WasteSteps.Count }
                    ? published.Select(s => s.ToStep()).ToList()
                    : WasteSteps.Defaults;
            }
            catch (Exception ex) when (IsApiUnavailable(ex))
            {
                // API'et svarer ikke: skærmen viser standard-indholdet i stedet for en fejl
                return WasteSteps.Defaults;
            }
        }

        public async Task<IReadOnlyList<MaterialJourney>> GetMaterialJourneysAsync()
        {
            try
            {
                var published = await GetPublishedMaterialJourneysAsync();

                return published is { Count: > 0 }
                    ? published.Select(j => j.ToJourney()).Where(j => j.Lines.Count > 0).ToList()
                    : MaterialJourneys.Defaults;
            }
            catch (Exception ex) when (IsApiUnavailable(ex))
            {
                return MaterialJourneys.Defaults;
            }
        }

        public Task<IReadOnlyList<WasteStepContent>?> GetPublishedWasteHierarchyAsync() =>
            GetPublishedAsync<WasteStepContent>(WasteHierarchyUrl);

        public Task<IReadOnlyList<MaterialJourneyContent>?> GetPublishedMaterialJourneysAsync() =>
            GetPublishedAsync<MaterialJourneyContent>(MaterialJourneysUrl);

        // Fejl, der betyder at API'et ikke kan svare lige nu (nede, fejlkode eller ulæseligt svar)
        public static bool IsApiUnavailable(Exception ex) =>
            ex is HttpRequestException or NotSupportedException or JsonException;

        // 404 = intet udgivet
        private async Task<IReadOnlyList<T>?> GetPublishedAsync<T>(string url)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<IReadOnlyList<T>>();
        }
    }
}
