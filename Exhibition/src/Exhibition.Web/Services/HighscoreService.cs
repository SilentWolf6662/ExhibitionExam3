using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Net.Http.Json;

namespace Exhibition.Web.Services
{
    public class HighscoreService(HttpClient httpClient) : IHighscoreService
    {
        private readonly string baseUrl = "https://localhost:7124";

        // Henter de bedste resultater: GET api/highscore/quiz/{quizId}?count=10
        async Task<IReadOnlyList<HighscoreResponse>> IHighscoreService.GetTopForQuizAsync(Guid quizId, int count)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/highscore/quiz/{quizId}?count={count}");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<HighscoreResponse>>() ?? [];
        }
    }
}