using Exhibition.ContractsLib.Requests;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Net.Http.Json;

namespace Exhibition.Web.Services
{
    public class PlayerService(HttpClient httpClient) : IPlayerService
    {
        private readonly string baseUrl = "https://localhost:7124";

        // Opretter en spiller: POST api/player
        async Task<Guid> IPlayerService.CreatePlayerAsync(Guid quizId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/player")
            {
                // Laver PlayerCreateRequest om til JSON i body'en
                Content = JsonContent.Create(new PlayerCreateRequest(quizId))
            };
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            // API'et svarer med den nye spillers Id
            return await response.Content.ReadFromJsonAsync<Guid>();
        }

        // Sender et svar: POST api/player/{playerId}/answers
        async Task<bool> IPlayerService.AnswerAsync(Guid playerId, Guid questionId, Guid answerOptionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl}/api/player/{playerId}/answers")
            {
                Content = JsonContent.Create(new PlayerAnswerCreateRequest(questionId, answerOptionId))
            };
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            // API'et svarer true hvis svaret var rigtigt
            return await response.Content.ReadFromJsonAsync<bool>();
        }
    }
}