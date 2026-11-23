using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Shared.Exhibition.ContractsLib.Responses;
using System.Net.Http.Json;
namespace Exhibition.Web.Services
{
    public class ExhibitionService(HttpClient httpClient) : IExhibitionService
    {
        private readonly string baseUrl = "https://localhost:7077";

        // Hent alle Exhibitions
        async Task<IReadOnlyList<ExhibitionResponse>> IExhibitionService.GetAllExhibitionsAsync()
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: https://localhost:7124/api/exhibition)
            var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/exhibition");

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
        async Task<IReadOnlyList<ExhibitionResponse>> IExhibitionService.GetExhibitionByIdAsync(Guid exhibitionId)
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: https://localhost:7124/api/exhibition/{exhibitionId})
            var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/exhibition/{exhibitionId}");

            // Anmodningen skal inkludere legitimationsoplysninger (cookies, autorisation osv) i browseren
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            // Sender anmodningen til serveren og venter på svaret
            using var response = await httpClient.SendAsync(request);

            // Sikre at svaret er succesfuldt (statuscode 2xx), ellers kastes en exception
            response.EnsureSuccessStatusCode();

            // Læser og deserialiserer 'response' indholdet som JSON, til en liste af 'ExhibitionResponse' objekter
            var result = await response.Content.ReadFromJsonAsync<IReadOnlyList<ExhibitionResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize exhibition-by-id");
            return result;
        }
    }
}
