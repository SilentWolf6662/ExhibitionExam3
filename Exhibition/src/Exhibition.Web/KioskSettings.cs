namespace Exhibition.Web;

/// <summary>
/// Indstillinger for skærmen, læses fra wwwroot/appsettings.json ("Kiosk").
/// ExhibitionId: udstillingen skærmen viser.
/// IdleSeconds: hvor længe uden tryk før skærmen spørger "Er du der stadig?".
/// PromptSeconds: hvor længe spørgsmålet vises, før skærmen går tilbage til udstillingen.
/// MinLoadingMilliseconds: siderne viser "indlæser" mindst så længe, så man kan nå at se Otto gå. 0 = slået fra.
/// </summary>
public record KioskSettings(Guid ExhibitionId, int IdleSeconds, int PromptSeconds, int MinLoadingMilliseconds)
{
    // Udstillingens titel som URL-del. Sættes af ExhibitionPage, første gang udstillingen er hentet.
    // Indtil da bruges id'et, og ExhibitionPage skifter selv URL'en til titlen
    public string? ExhibitionSlug { get; set; }

    public string ExhibitionUrl => ExhibitionSlug != null
        ? $"/exhibition/{ExhibitionSlug}"
        : $"/exhibition/{ExhibitionId}";
}
