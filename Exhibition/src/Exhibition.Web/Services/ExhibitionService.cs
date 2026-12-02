using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Exhibition.ContractsLib.Responses;
using System.Net.Http.Json;
namespace Exhibition.Web.Services
{
    public class ExhibitionService(HttpClient httpClient) : IExhibitionService
    {

        // Hent alle Exhibitions
        async Task<IReadOnlyList<ExhibitionResponse>> IExhibitionService.GetAllExhibitionsAsync()
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: api/exhibition)
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/exhibition");

            // Anmodningen skal inkludere legitimationsoplysninger (cookies, autorisation osv) i browseren
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            // Sender anmodningen til serveren og venter på svaret
            using var response = await httpClient.SendAsync(request);

            // Sikre at svaret er succesfuldt (statuscode 2xx), ellers kastes en exception
            response.EnsureSuccessStatusCode();

            // Læser og deserialiserer 'response' indholdet som JSON, til en liste af 'ExhibitionResponse' objekter
            var list = await response.Content.ReadFromJsonAsync<IReadOnlyList<ExhibitionResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize exhibitions");
            return list;
        }

        // Hent Exhibition efter ID
        async Task<ExhibitionResponse> IExhibitionService.GetExhibitionByIdAsync(Guid exhibitionId)
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: api/exhibition/{exhibitionId})
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/exhibition/{exhibitionId}");

            // Anmodningen skal inkludere legitimationsoplysninger (cookies, autorisation osv) i browseren
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            // Sender anmodningen til serveren og venter på svaret
            using var response = await httpClient.SendAsync(request);

            // Sikre at svaret er succesfuldt (statuscode 2xx), ellers kastes en exception
            response.EnsureSuccessStatusCode();

            // Læser og deserialiserer 'response' indholdet som JSON, til et 'ExhibitionResponse' objekt
            var result = await response.Content.ReadFromJsonAsync<ExhibitionResponse>()
                ?? throw new InvalidOperationException("Could not deserialize exhibition-by-id");
            return result;
        }

        // Hent Exhibition ud fra titlen i URL'en. API'et kan kun slå op på id, så alle hentes og titlerne sammenlignes
        async Task<ExhibitionResponse?> IExhibitionService.GetExhibitionBySlugAsync(string slug)
        {
            var all = await ((IExhibitionService)this).GetAllExhibitionsAsync();
            return all.FirstOrDefault(e => Slug.From(e.Title) == slug);
        }
    }
}
