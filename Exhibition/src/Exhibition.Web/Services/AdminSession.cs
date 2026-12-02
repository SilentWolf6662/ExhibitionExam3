using System.Text.Json;
using Microsoft.JSInterop;

namespace Exhibition.Web.Services
{
    // Husker hvem der er logget ind på admin-siderne.
    // Login gemmes i browserens sessionStorage, så det overlever genindlæsning (F5),
    // men forsvinder, når fanen lukkes. Tokenet udløber desuden efter Jwt:ExpiresMinutes (60 minutter)
    public class AdminSession(IJSRuntime js)
    {
        private const string StorageKey = "admin.session";

        public string? Username { get; private set; }
        public string? Token { get; private set; }
        public DateTime ExpiresAt { get; private set; }

        public bool IsLoggedIn => Token is not null && ExpiresAt > DateTime.UtcNow;

        // Tokenet er udløbet midt i arbejdet. Siden (og det der er skrevet) bliver stående,
        // og layoutet viser login ovenpå, så man kan logge ind igen og trykke gem igen
        public bool NeedsReLogin { get; private set; }

        // Der er nogen, der arbejder på admin-siderne (logget ind, eller udløbet men ikke logget ud)
        public bool HasUser => Username is not null;

        // Layoutet lytter, så det kan skifte mellem login og admin-siderne
        public event Action? Changed;

        private record StoredSession(string Username, string Token, DateTime ExpiresAt);

        // Kaldes én gang ved opstart (Program.cs). Et udløbet login fjernes
        public async Task RestoreAsync()
        {
            try
            {
                var json = await js.InvokeAsync<string?>("sessionStorage.getItem", StorageKey);
                if (string.IsNullOrEmpty(json))
                    return;

                var stored = JsonSerializer.Deserialize<StoredSession>(json);
                if (stored is null || stored.ExpiresAt <= DateTime.UtcNow)
                {
                    await js.InvokeVoidAsync("sessionStorage.removeItem", StorageKey);
                    return;
                }

                Username = stored.Username;
                Token = stored.Token;
                ExpiresAt = stored.ExpiresAt;
            }
            catch (Exception ex) when (ex is JSException or JsonException)
            {
                // Ingen lagring (fx privat vindue) eller ødelagte data: man logger bare ind igen
            }
        }

        public void SignIn(string username, string token, DateTime expiresAt)
        {
            Username = username;
            Token = token;
            ExpiresAt = expiresAt;
            NeedsReLogin = false;
            Save(JsonSerializer.Serialize(new StoredSession(username, token, expiresAt)));
            Changed?.Invoke();
        }

        // Logger helt ud (knappen "Log ud")
        public void SignOut()
        {
            if (Username is null && Token is null)
                return;

            Username = null;
            Token = null;
            NeedsReLogin = false;
            Save(null);
            Changed?.Invoke();
        }

        // Tokenet er udløbet eller afvist (401). Brugernavnet huskes, så login kan vises ovenpå siden
        public void Expire()
        {
            if (NeedsReLogin || Username is null)
                return;

            Token = null;
            NeedsReLogin = true;
            Save(null);
            Changed?.Invoke();
        }

        // Gemmes i baggrunden. Fejler det, virker login stadig, indtil siden genindlæses
        private async void Save(string? json)
        {
            try
            {
                if (json is null)
                    await js.InvokeVoidAsync("sessionStorage.removeItem", StorageKey);
                else
                    await js.InvokeVoidAsync("sessionStorage.setItem", StorageKey, json);
            }
            catch (JSException)
            {
            }
        }
    }
}
