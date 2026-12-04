using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Net.Http.Json;
using System.Net;

namespace Exhibition.Web.Services
{
    public class HighscoreService(HttpClient httpClient) : IHighscoreService
    {
        // Henter de bedste resultater: GET api/highscore/quiz/{quizId}?count=10
        async Task<IReadOnlyList<HighscoreResponse>> IHighscoreService.GetTopForQuizAsync(Guid quizId, int count)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/highscore/quiz/{quizId}?count={count}");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<List<HighscoreResponse>>() ?? [];
        }

        // Henter én spillers highscore: GET api/highscore/{playerId}
        async Task<HighscoreResponse?> IHighscoreService.GetForPlayerAsync(Guid playerId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/highscore/{playerId}");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);

            // 404 betyder bare, at spilleren ikke har en score endnu
            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<HighscoreResponse>();
        }

        // Sammenligner med alle gæster: GET api/highscore/{playerId}/comparison
        async Task<HighscoreComparisonResponse?> IHighscoreService.GetComparisonAsync(Guid playerId)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"api/highscore/{playerId}/comparison");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<HighscoreComparisonResponse>();
        }
    }
}