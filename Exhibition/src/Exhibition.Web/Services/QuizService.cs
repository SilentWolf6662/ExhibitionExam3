using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Exhibition.ContractsLib.Responses;
using System.Net.Http.Json;

namespace Exhibition.Web.Services
{
    public class QuizService(HttpClient httpClient) : IQuizService
    {
        private readonly string baseUrl = "https://localhost:7278";

        // Hent Quiz til Exhibition efter ExhibitionID
        async Task<IReadOnlyList<QuizResponse>> IQuizService.GetQuizzesForExhibitionByExIdAsync(Guid exhibitionId)
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: https://localhost:7124/api/exhibition/{exhibitionId})
            var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/quiz/exhibition/{exhibitionId}");

            // Anmodningen skal inkludere legitimationsoplysninger (cookies, autorisation osv) i browseren
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            // Sender anmodningen til serveren og venter på svaret
            using var response = await httpClient.SendAsync(request);

            // Sikre at svaret er succesfuldt (statuscode 2xx), ellers kastes en exception
            response.EnsureSuccessStatusCode();

            // Læser og deserialiserer 'response' indholdet som JSON, til et 'IReadOnlyList<QuizResponse>' objekt
            var result = await response.Content.ReadFromJsonAsync<IReadOnlyList<QuizResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize quizzes for exhibition");
            return result;
        }
    }
}
