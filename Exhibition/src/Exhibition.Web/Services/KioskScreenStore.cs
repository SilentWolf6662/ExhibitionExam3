using Microsoft.JSInterop;

namespace Exhibition.Web.Services
{
    // Husker hvilken udstilling DENNE skærm viser. Valget gemmes i browserens localStorage,
    // så det kun gælder den skærm (browser), hvor det er valgt på admin-siden.
    // Uden et gemt valg bruges Kiosk:ExhibitionId fra wwwroot/appsettings.json
    public class KioskScreenStore(IJSRuntime js, KioskSettings kiosk)
    {
        private const string Key = "kiosk.exhibitionId";

        // Kaldes én gang ved opstart (Program.cs), før den første side vises
        public async Task LoadAsync()
        {
            try
            {
                var saved = await js.InvokeAsync<string?>("localStorage.getItem", Key);
                if (Guid.TryParse(saved, out var exhibitionId))
                    kiosk.UseExhibition(exhibitionId);
            }
            catch (JSException)
            {
                // localStorage kan være slået fra (fx privat vindue). Så bruges appsettings.json
            }
        }

        public async Task SaveAsync(Guid exhibitionId, string? slug)
        {
            kiosk.UseExhibition(exhibitionId, slug);
            await TryAsync(() => js.InvokeVoidAsync("localStorage.setItem", Key, exhibitionId.ToString()));
        }

        // Tilbage til udstillingen i appsettings.json
        public async Task ResetAsync()
        {
            kiosk.UseExhibition(kiosk.DefaultExhibitionId);
            await TryAsync(() => js.InvokeVoidAsync("localStorage.removeItem", Key));
        }

        private static async Task TryAsync(Func<ValueTask> action)
        {
            try
            {
                await action();
            }
            catch (JSException)
            {
                throw new AdminApiException("Valget kunne ikke gemmes i browseren. Er lagring af data slået fra?");
            }
        }
    }
}
