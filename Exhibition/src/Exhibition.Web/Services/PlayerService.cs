using Exhibition.ContractsLib.Requests;
using Exhibition.ContractsLib.Responses;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using System.Net.Http.Json;

namespace Exhibition.Web.Services
{
    public class PlayerService(HttpClient httpClient) : IPlayerService
    {

        // Opretter en spiller: POST api/player
        async Task<Guid> IPlayerService.CreatePlayerAsync(Guid quizId, bool isPreview)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"api/player")
            {
                // Laver PlayerCreateRequest om til JSON i body'en
                Content = JsonContent.Create(new PlayerCreateRequest(quizId, isPreview))
            };
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            // API'et svarer med den nye spillers Id
            return await response.Content.ReadFromJsonAsync<Guid>();
        }

        // Sender et svar: POST api/player/{playerId}/answers
        async Task<AnswerResultResponse> IPlayerService.AnswerAsync(Guid playerId, Guid questionId, Guid answerOptionId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"api/player/{playerId}/answers")
            {
                Content = JsonContent.Create(new PlayerAnswerCreateRequest(questionId, answerOptionId))
            };
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            // API'et svarer med rigtigt/forkert og spørgsmålets forklaring
            return (await response.Content.ReadFromJsonAsync<AnswerResultResponse>())!;
        }

        // Starter forfra med samme spiller: POST api/player/{playerId}/restart
        async Task IPlayerService.RestartAsync(Guid playerId)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, $"api/player/{playerId}/restart");
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            using var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
        }
    }
}