namespace Exhibition.Web;

/// <summary>
/// Et farvetema til skærmen. Main er hovedfarven (baren, titler, knapper), Dark bruges ved tryk/hover
/// og Light som lys baggrund. Alle hovedfarver er mørke nok til hvid tekst
/// </summary>
public record KioskTheme(string Key, string Name, string Main, string Dark, string Light);

/// <summary>
/// De farvetemaer, admin kan vælge mellem for en udstilling (gemmes som Key på udstillingen i Core).
/// Faste temaer i stedet for en fri farvevælger, så der altid er god kontrast og et pænt resultat
/// </summary>
public static class KioskThemes
{
    public static readonly IReadOnlyList<KioskTheme> All =
    [
        new("skov", "Skovgrøn", "#1f5f3a", "#174a2d", "#e6f2ea"),
        new("hav", "Havblå", "#1d4e89", "#163b68", "#e3edf8"),
        new("solnedgang", "Solnedgang", "#c2410c", "#9a3412", "#fdeee4"),
        new("lyng", "Lyng", "#6b2f8a", "#522269", "#f2e8f7"),
        new("jord", "Jordbrun", "#7c4a2d", "#5e3820", "#f4ebe4"),
        new("nat", "Nattehimmel", "#1f2a44", "#141c30", "#e7e9ef"),
    ];

    public static KioskTheme Default => All[0];

    // Ukendt eller tomt tema giver standard-temaet, så skærmen aldrig mangler farver
    public static KioskTheme Get(string? key) =>
        All.FirstOrDefault(t => t.Key == key?.Trim().ToLowerInvariant()) ?? Default;

    // CSS-variabler til skærmen. --rz-* er Radzens egne farver, så Radzen-knapper (fx "Prøv igen") følger temaet
    public static string CssVariables(KioskTheme theme) =>
        $"--kiosk-theme: {theme.Main}; --kiosk-theme-dark: {theme.Dark}; --kiosk-theme-light: {theme.Light}; " +
        $"--rz-primary: {theme.Main}; --rz-primary-dark: {theme.Dark}; --rz-primary-darker: {theme.Dark}; " +
        $"--rz-primary-light: {theme.Main}; --rz-primary-lighter: {theme.Light}; --rz-on-primary: #ffffff;";
}
