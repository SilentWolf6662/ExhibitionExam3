using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Exhibition.ContractsLib.Responses;
using System.Net.Http.Json;

namespace Exhibition.Web.Services
{
    public class QuizService(HttpClient httpClient) : IQuizService
    {

        // Hent Quiz til Exhibition efter ExhibitionID
        async Task<IReadOnlyList<QuizResponse>> IQuizService.GetQuizzesForExhibitionByExIdAsync(Guid exhibitionId)
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: api/exhibition/{exhibitionId})
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/quiz/exhibition/{exhibitionId}");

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

        // Hent Quiz efter QuizID
        async Task<QuizResponse?> IQuizService.GetQuizByIdAsync(Guid quizId)
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: api/exhibition/{exhibitionId})
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/quiz/{quizId}");

            // Anmodningen skal inkludere legitimationsoplysninger (cookies, autorisation osv) i browseren
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            // Sender anmodningen til serveren og venter på svaret
            using var response = await httpClient.SendAsync(request);

            // Sikre at svaret er succesfuldt (statuscode 2xx), ellers kastes en exception
            response.EnsureSuccessStatusCode();

            // Læser og deserialiserer 'response' indholdet som JSON, til et 'QuizResponse' objekt
            var result = (await response.Content.ReadFromJsonAsync<QuizResponse>() ?? null)
                ?? throw new InvalidOperationException("Could not deserialize the quiz");
            return result;
        }

        // Hent Quiz ud fra titlen i URL'en. API'et kan kun slå op på id, så alle quizzer hentes og titlerne sammenlignes
        async Task<QuizResponse?> IQuizService.GetQuizBySlugAsync(string slug)
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: api/quiz)
            var request = new HttpRequestMessage(HttpMethod.Get, "api/quiz");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var all = await response.Content.ReadFromJsonAsync<IReadOnlyList<QuizResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize quizzes");
            return all.FirstOrDefault(q => Slug.From(q.Title) == slug);
        }
    }
}
