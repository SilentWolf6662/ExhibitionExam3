namespace Exhibition.Web.Services
{
    // Husker hvem der er logget ind på admin-siderne. Tokenet ligger kun i hukommelsen,
    // så man skal logge ind igen, hvis siden genindlæses
    public class AdminSession
    {
        public string? Username { get; private set; }
        public string? Token { get; private set; }
        public DateTime ExpiresAt { get; private set; }

        public bool IsLoggedIn => Token is not null && ExpiresAt > DateTime.UtcNow;

        // Layoutet lytter, så det kan skifte mellem login og admin-siderne
        public event Action? Changed;

        public void SignIn(string username, string token, DateTime expiresAt)
        {
            Username = username;
            Token = token;
            ExpiresAt = expiresAt;
            Changed?.Invoke();
        }

        public void SignOut()
        {
            if (Token is null)
                return;

            Username = null;
            Token = null;
            Changed?.Invoke();
        }
    }
}
