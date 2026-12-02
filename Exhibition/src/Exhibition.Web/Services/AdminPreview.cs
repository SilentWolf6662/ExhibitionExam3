using Microsoft.AspNetCore.Components;

namespace Exhibition.Web.Services
{
    // Husker hvilken admin-side "Se som gæst" blev åbnet fra, så gæstesiderne kan vise "Tilbage til admin".
    // Gælder, til man går tilbage til admin (AdminLayout stopper forhåndsvisningen)
    public class AdminPreview(NavigationManager navigation)
    {
        // Admin-siden man kom fra, fx "admin/udstillinger/{id}". null = ingen forhåndsvisning
        public string? ReturnUrl { get; private set; }

        public bool IsActive => ReturnUrl is not null;

        // MainLayout lytter, så baren kan vises/skjules
        public event Action? Changed;

        // Åbner en gæsteside og husker den admin-side, man står på nu
        public void Open(string guestUrl)
        {
            ReturnUrl = navigation.ToBaseRelativePath(navigation.Uri);
            Changed?.Invoke();
            navigation.NavigateTo(guestUrl);
        }

        // Tilbage til admin-siden, man kom fra
        public void Return()
        {
            var url = ReturnUrl ?? "admin";
            Stop();
            navigation.NavigateTo(url);
        }

        public void Stop()
        {
            if (ReturnUrl is null)
                return;

            ReturnUrl = null;
            Changed?.Invoke();
        }
    }
}
