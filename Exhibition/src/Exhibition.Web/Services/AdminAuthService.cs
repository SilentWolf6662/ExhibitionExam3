using System.Net;
using System.Net.Http.Json;
using Exhibition.Web.ServiceInterfaces;
using Microsoft.AspNetCore.Components.WebAssembly.Http;
using Shared.Exhibition.ContractsLib.Requests;

namespace Exhibition.Web.Services
{
    public class AdminAuthService(HttpClient httpClient, AdminApi api, AdminSession session) : IAdminAuthService
    {
        // Svaret fra api/administrator/login
        private record LoginResult(string Token, DateTime ExpiresAt);

        public async Task<bool> LoginAsync(string username, string password)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, "api/administrator/login")
            {
                Content = JsonContent.Create(new LoginRequest(username, password)),
            };
            // Så browseren gemmer API'ets HttpOnly-cookie
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            HttpResponseMessage response;
            try
            {
                response = await httpClient.SendAsync(request);
            }
            catch (HttpRequestException)
            {
                throw new AdminApiException("Kunne ikke få forbindelse til serveren. Prøv igen om lidt.");
            }

            using (response)
            {
                // API'et svarer ens ved forkert brugernavn og forkert adgangskode
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return false;

                // API'et tillader kun 10 forsøg pr. minut
                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                    throw new AdminApiException("For mange forsøg. Vent et minut, og prøv igen.");

                if (!response.IsSuccessStatusCode)
                    throw new AdminApiException("Serveren kunne ikke logge dig ind. Prøv igen om lidt.");

                var result = await response.Content.ReadFromJsonAsync<LoginResult>()
                    ?? throw new AdminApiException("Svaret fra serveren kunne ikke læses.");

                session.SignIn(username.Trim().ToLowerInvariant(), result.Token, result.ExpiresAt);
                return true;
            }
        }

        public async Task LogoutAsync()
        {
            try
            {
                await api.SendAsync(HttpMethod.Post, "api/administrator/logout");
            }
            catch (AdminApiException)
            {
                // Logges ud her i browseren alligevel
            }

            session.SignOut();
        }

        public Task<Guid> CreateAdministratorAsync(string username, string password) =>
            api.SendAsync<Guid>(HttpMethod.Post, "api/administrator", new AdministratorCreateRequest(username, password));

        public Task<IReadOnlyList<Exhibition.ContractsLib.Responses.AdministratorResponse>> GetAdministratorsAsync() =>
            api.GetAsync<IReadOnlyList<Exhibition.ContractsLib.Responses.AdministratorResponse>>("api/administrator");

        public Task ChangePasswordAsync(Guid administratorId, string password) =>
            api.SendAsync(HttpMethod.Put, $"api/administrator/{administratorId}/password", new AdministratorPasswordRequest(password));

        public Task DeleteAdministratorAsync(Guid administratorId) =>
            api.SendAsync(HttpMethod.Delete, $"api/administrator/{administratorId}");
    }
}
