namespace Exhibition.Web;

/// <summary>
/// Indstillinger for skærmen, læses fra wwwroot/appsettings.json ("Kiosk").
/// DefaultExhibitionId: udstillingen skærmen viser, hvis der ikke er valgt en anden på admin-siden.
/// IdleSeconds: hvor længe uden tryk før skærmen spørger "Er du der stadig?".
/// PromptSeconds: hvor længe spørgsmålet vises, før skærmen går tilbage til udstillingen.
/// MinLoadingMilliseconds: siderne viser "indlæser" mindst så længe, så man kan nå at se Otto gå. 0 = slået fra.
/// </summary>
public record KioskSettings(Guid DefaultExhibitionId, int IdleSeconds, int PromptSeconds, int MinLoadingMilliseconds)
{
    // Udstillingen skærmen viser lige nu. Kan skiftes på admin-siden (gemmes i browseren, se KioskScreenStore)
    public Guid ExhibitionId { get; private set; } = DefaultExhibitionId;

    // true når skærmen viser en anden udstilling end den i appsettings.json
    public bool IsChangedOnThisScreen => ExhibitionId != DefaultExhibitionId;

    // Udstillingens titel som URL-del. Sættes af ExhibitionPage, første gang udstillingen er hentet.
    // Indtil da bruges id'et, og ExhibitionPage skifter selv URL'en til titlen
    public string? ExhibitionSlug { get; set; }

    public string ExhibitionUrl => ExhibitionSlug != null
        ? $"/exhibition/{ExhibitionSlug}"
        : $"/exhibition/{ExhibitionId}";

    // Skifter skærmens udstilling. Slug kan være null, så bruges id'et i URL'en
    public void UseExhibition(Guid exhibitionId, string? slug = null)
    {
        ExhibitionId = exhibitionId;
        ExhibitionSlug = slug;
    }
}
