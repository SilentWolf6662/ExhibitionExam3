using System.Globalization;
using System.Text;

namespace Exhibition.Web;

/// <summary>
/// Laver en titel om til en pæn URL-del ("slug"), fx "Mød Otto på RCV" -> "moed-otto-paa-rcv".
/// Siderne viser titlen i URL'en, men slår id'et op bag kulisserne (se fx ExhibitionPage).
/// </summary>
public static class Slug
{
    public static string From(string text)
    {
        // Danske bogstaver skrives om, så de kan stå i en URL
        var lower = text.ToLowerInvariant()
            .Replace("æ", "ae")
            .Replace("ø", "oe")
            .Replace("å", "aa");

        // Fjerner accenter, fx "é" -> "e"
        var normalized = lower.Normalize(NormalizationForm.FormD);

        var slug = new StringBuilder();
        foreach (var c in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsAsciiLetterOrDigit(c))
                slug.Append(c);
            else if (slug.Length > 0 && slug[^1] != '-')
                slug.Append('-'); // Mellemrum og tegn bliver til én bindestreg
        }

        return slug.ToString().TrimEnd('-');
    }
}
