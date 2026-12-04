using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.WebAssembly.Http;

namespace Exhibition.Web.Services
{
    // Fælles kode til admin-kaldene: sender tokenet med og laver API'ets fejl om til en dansk besked
    public class AdminApi(HttpClient httpClient, AdminSession session)
    {
        public async Task<T> GetAsync<T>(string url)
        {
            using var response = await SendRawAsync(HttpMethod.Get, url, null);
            return await ReadAsync<T>(response);
        }

        // Som GetAsync, men 404 giver null i stedet for en fejl (fx når en side ingen kladde har)
        public async Task<T?> GetOrNullAsync<T>(string url) where T : class
        {
            using var response = await SendRawAsync(HttpMethod.Get, url, null, allowNotFound: true);
            return response.StatusCode == HttpStatusCode.NotFound ? null : await ReadAsync<T>(response);
        }

        // Til POST, der returnerer fx det nye id
        public async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null)
        {
            using var response = await SendRawAsync(method, url, body);
            return await ReadAsync<T>(response);
        }

        // Til PUT/DELETE, der ikke returnerer noget
        public async Task SendAsync(HttpMethod method, string url, object? body = null)
        {
            using var response = await SendRawAsync(method, url, body);
        }

        private async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string url, object? body, bool allowNotFound = false)
        {
            // Tokenet er udløbet: der sendes ikke noget, og login vises ovenpå siden
            if (session.Token is not null && !session.IsLoggedIn)
            {
                session.Expire();
                throw new AdminApiException(ReLoginMessage);
            }

            var request = new HttpRequestMessage(method, url);
            request.SetBrowserRequestCredentials(BrowserRequestCredentials.Include);

            if (session.Token is not null)
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);

            if (body is not null)
                request.Content = JsonContent.Create(body, body.GetType());

            HttpResponseMessage response;
            try
            {
                response = await httpClient.SendAsync(request);
            }
            catch (HttpRequestException)
            {
                throw new AdminApiException("Kunne ikke få forbindelse til serveren. Prøv igen om lidt.");
            }

            if (response.IsSuccessStatusCode || (allowNotFound && response.StatusCode == HttpStatusCode.NotFound))
                return response;

            using (response)
            {
                // Tokenet er udløbet eller ugyldigt: tilbage til login
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    session.Expire();
                    throw new AdminApiException(ReLoginMessage);
                }

                throw new AdminApiException(await ReadErrorAsync(response));
            }
        }

        private const string ReLoginMessage = "Du er blevet logget ud. Log ind igen, og tryk så gem igen. Det, du har skrevet, er ikke gemt endnu.";

        private static async Task<T> ReadAsync<T>(HttpResponseMessage response) =>
            await response.Content.ReadFromJsonAsync<T>()
            ?? throw new AdminApiException("Svaret fra serveren kunne ikke læses.");

        // API'et svarer med en tekst (DomainException-beskeden) eller ProblemDetails ved valideringsfejl
        private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            var text = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrWhiteSpace(text))
            {
                try
                {
                    using var json = JsonDocument.Parse(text);
                    var root = json.RootElement;

                    if (root.ValueKind == JsonValueKind.String)
                        return root.GetString()!;

                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        // Valideringsfejl: den første besked vises
                        if (root.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                            foreach (var field in errors.EnumerateObject())
                                foreach (var message in field.Value.EnumerateArray())
                                    return message.GetString() ?? "Ugyldige oplysninger.";
                    }
                }
                catch (JsonException)
                {
                    // Ikke JSON, men almindelig tekst fra BadRequest(ex.Message)
                    return text.Trim();
                }
            }

            return response.StatusCode switch
            {
                HttpStatusCode.BadRequest => "Oplysningerne er ikke gyldige.",
                HttpStatusCode.NotFound => "Det findes ikke længere. Opdater siden.",
                HttpStatusCode.Conflict => "Nogen har ændret det samme imens. Opdater siden og prøv igen.",
                HttpStatusCode.Forbidden => "Du har ikke adgang til dette.",
                _ => "Serveren kunne ikke udføre handlingen. Prøv igen om lidt.",
            };
        }
    }
}
