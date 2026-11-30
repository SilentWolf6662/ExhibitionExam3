using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Buffers.Text;
using System.Net.Http.Json;

namespace Exhibition.Web.Services
{
    public class QuestionService(HttpClient httpClient) : IQuestionService
    {
        private readonly string baseUrl = "https://localhost:7124";
        // Hent Question efter QuizID
        async Task<IReadOnlyList<dynamic>> IQuestionService.GetQuestionsForQuizByQuizIdAsync(Guid quizId)
        {

            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: https://localhost:7124/api/exhibition/{exhibitionId})
            var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/quiz/{quizId}");

            // Anmodningen skal inkludere legitimationsoplysninger (cookies, autorisation osv) i browseren
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            // Sender anmodningen til serveren og venter på svaret
            using var response = await httpClient.SendAsync(request);

            // Sikre at svaret er succesfuldt (statuscode 2xx), ellers kastes en exception
            response.EnsureSuccessStatusCode();

            // Læser og deserialiserer 'response' indholdet som JSON, til et 'QuizResponse' objekt
            var result = await response.Content.ReadFromJsonAsync<IReadOnlyList<dynamic>>()
                ?? throw new InvalidOperationException("Could not deserialize the questions");
            return result;
        }
    }
}
