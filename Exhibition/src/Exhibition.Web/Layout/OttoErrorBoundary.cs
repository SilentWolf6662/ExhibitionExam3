using Exhibition.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Exhibition.Web.Layout;

/// <summary>
/// ErrorBoundary hvor Otto fortæller om fejlen i stedet for en fejlbesked på siden.
/// Bruges i MainLayout ligesom en almindelig ErrorBoundary.
/// </summary>
public class OttoErrorBoundary : ErrorBoundary
{
    [Inject]
    private LayoutState LayoutState { get; set; } = default!;

    // Kaldes af Blazor, når en side kaster en fejl
    protected override async Task OnErrorAsync(Exception exception)
    {
        // Fejlen logges stadig i browserens konsol, så den kan findes under udvikling
        await base.OnErrorAsync(exception);

        // Otto skal kunne ses, også hvis siden havde skjult ham (fx quizresultatet)
        LayoutState.SetDecoration(true);
        LayoutState.OttoSay("Undskyld, jeg kunne ikke vise siden lige nu. Prøv igen om lidt, eller gå tilbage til startskærmen.");
    }
}
