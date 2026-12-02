using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Entities;

// Aggregate root, faktabokse og sub-faktabokse ændres kun gennem udstillingen
public class Exhibition
{
    public Guid Id { get; private set; }
    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    // Farvetemaet skærmen bruger for udstillingen (fx "skov" eller "hav"). Navnene og farverne findes i web-appen (KioskThemes)
    public const string DefaultTheme = "skov";
    public const int MaxThemeLength = 30;
    public string Theme { get; private set; } = DefaultTheme;

    private Exhibition() { } // Til EF Core

    private Exhibition(string title, string? description = null)
    {
        Id = Guid.NewGuid();
        Update(title, description);
    }

    public static Exhibition Create(string title, string? description = null)
    {
        var exhibition = new Exhibition(title, description);
        return exhibition;
    }

    // Bruges både ved oprettelse og når admin retter udstillingen
    public void Update(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("En udstilling skal have en titel");

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
    }

    // Tomt tema = standard. Kun små bogstaver, tal og bindestreg, så navnet altid kan bruges som nøgle
    public void ChangeTheme(string? theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
        {
            Theme = DefaultTheme;
            return;
        }

        var value = theme.Trim().ToLowerInvariant();

        if (value.Length > MaxThemeLength || !value.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-'))
            throw new DomainException("Ugyldigt farvetema");

        Theme = value;
    }
}
