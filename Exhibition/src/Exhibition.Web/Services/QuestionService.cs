using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Buffers.Text;
using System.Net.Http.Json;

namespace Exhibition.Web.Services
{
    public class QuestionService(HttpClient httpClient) : IQuestionService
    {
        // Hent Questions efter QuizID
        async Task<IReadOnlyList<QuestionResponse>> IQuestionService.GetQuestionsForQuizAsync(Guid quizId)
        {
            // Opretter en HttpRequestMessage med GET-metoden og URL'en til API-endpointet (URL: api/quiz/{quizId}/question)
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/quiz/{quizId}/question");

            // Anmodningen skal inkludere legitimationsoplysninger (cookies, autorisation osv) i browseren
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            // Sender anmodningen til serveren og venter på svaret
            using var response = await httpClient.SendAsync(request);

            // Sikre at svaret er succesfuldt (statuscode 2xx), ellers kastes en exception
            response.EnsureSuccessStatusCode();

            // Læser og deserialiserer 'response' indholdet som JSON, til et 'QuestionResponse' objekt
            var list = await response.Content.ReadFromJsonAsync<IReadOnlyList<QuestionResponse>>()
                ?? throw new InvalidOperationException("Could not deserialize questions for quiz");
            return list;
        }
    }
}
