using Exhibition.ContractsLib.Responses;

namespace Exhibition.Web;

// Hvor en knap på startsiden kommer fra
public enum StartPageButtonKind
{
    Quiz,          // Udstillingens quiz (vælges på quizzens admin-side)
    FixedPage,     // Fast side (Affaldshierarki, se WasteHierarchyPage). Indholdet rettes under /admin/faste-sider
    FactPage,      // Faktaside valgt til en fakta-knap under /admin/fakta
    DefaultPage,   // Standard-side, fordi ingen faktaside har fakta-knappen
}

/// <summary>
/// En knap (blob) på udstillingens startside.
/// IsShown = false: knappen vises ikke for gæster (fx ingen quiz), men admin-oversigten viser den, så man kan se hvorfor.
/// Source: hvad knappen åbner, skrevet til admin. AdminUrl: hvor indholdet rettes (tom = kan ikke rettes i admin).
/// </summary>
public record StartPageButton(
    string Text,
    string Url,
    StartPageButtonKind Kind,
    bool IsShown,
    string Source,
    string AdminUrl,
    int? FactSlot = null);

/// <summary>
/// Bygger startsidens knapper. Bruges af både udstillingssiden (gæster) og admin-oversigten,
/// så admin altid viser præcis det, gæsterne ser
/// </summary>
public static class StartPage
{
    public static readonly (string Text, string Url) DefaultFactButton1 = ("Mød Otto på RCV", "/moed-otto");
    public static readonly (string Text, string Url) DefaultFactButton2 = ("Hvad sker der med...?", "/hvad-sker-der-med");

    // quizzes: udstillingens quizzer i den rækkefølge API'et giver dem. Startsiden viser kun den første
    public static IReadOnlyList<StartPageButton> Build(
        IReadOnlyList<QuizResponse> quizzes,
        IReadOnlyList<FactPageResponse> factPages,
        Guid exhibitionId)
    {
        var quiz = quizzes.FirstOrDefault();
        var quizButton = quiz != null
            ? new StartPageButton("Quiz", $"/quiz/{Slug.From(quiz.Title)}", StartPageButtonKind.Quiz, true,
                quizzes.Count > 1 ? $"Quizzen \"{quiz.Title}\" (udstillingen har {quizzes.Count} quizzer, kun én vises)" : $"Quizzen \"{quiz.Title}\"",
                $"/admin/quizzer/{quiz.Id}")
            : new StartPageButton("Quiz", "", StartPageButtonKind.Quiz, false,
                "Ingen quiz er koblet til udstillingen, så knappen vises ikke", "/admin/quizzer");

        return
        [
            quizButton,
            // Fast side: layoutet ligger fast, men indholdet rettes under Faste sider
            new StartPageButton("Affaldshierarki", "/affaldshierarki", StartPageButtonKind.FixedPage, true,
                "Fast side. Indholdet rettes under Faste sider", "/admin/faste-sider/affaldshierarki"),
            FactButton(1, DefaultFactButton1),
            FactButton(2, DefaultFactButton2),
        ];

        // Faktasiden der har fakta-knappen på denne udstilling, ellers standard-siden
        StartPageButton FactButton(int slot, (string Text, string Url) standard)
        {
            foreach (var factPage in factPages)
            {
                var button = factPage.Buttons?.FirstOrDefault(b => b.ExhibitionId == exhibitionId && b.Slot == slot);
                if (button != null)
                    return new StartPageButton(button.Text, $"/fakta/{Slug.From(factPage.Title)}", StartPageButtonKind.FactPage, true,
                        $"Faktasiden \"{factPage.Title}\"", $"/admin/fakta/{factPage.Id}", slot);
            }

            return new StartPageButton(standard.Text, standard.Url, StartPageButtonKind.DefaultPage, true,
                "Standard-siden (ingen faktaside har valgt knappen)", "/admin/fakta", slot);
        }
    }
}
