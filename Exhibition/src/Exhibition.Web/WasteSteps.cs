using Exhibition.Web.Services;

namespace Exhibition.Web;

// Ét trin på siden Affaldshierarki (WasteHierarchyPage). Trinnets nummer er dets plads i listen (1 = bedste løsning)
public record WasteStep(string Title, string Icon, string Color,
                        string Description, string Example, string OttoTip,
                        OttoPose Pose, bool Mirrored = false);

// Standard-trinnene. Vises, når intet er udgivet under /admin/faste-sider/affaldshierarki,
// eller hvis indholdet ikke kan hentes. Tekster og farver fra udstillingsprototypen
public static class WasteSteps
{
    // Siden er bygget til præcis fem trin (trappen bliver bredere for hvert trin)
    public const int Count = 5;

    public static readonly IReadOnlyList<WasteStep> Defaults =
    [
        new("Forebyggelse", "🌱", "#19763f",
            "Undgå at skabe affald i første omgang.",
            "Tag en drikkedunk med i stedet for at købe en ny flaske.",
            "Det bedste affald er det, vi slet ikke skaber.",
            OttoPose.Waving),
        new("Forberedelse til genbrug", "🔧", "#3b8f4e",
            "Gør en ting klar, så den kan bruges igen.",
            "Reparer en cykel med et punkteret dæk.",
            "Reparer det, før du smider det ud.",
            OttoPose.Waving, Mirrored: true),
        new("Genanvendelse", "♻️", "#73a942",
            "Materialet bliver lavet om til et nyt råmateriale.",
            "En aluminiumsdåse smeltes og bliver til nyt metal.",
            "Sorter rigtigt, så materialerne kan bruges igen.",
            OttoPose.Standing),
        new("Anden nyttiggørelse", "⚡", "#c28b25",
            "Affaldet bruges på en anden måde, ofte til energi.",
            "Noget restaffald kan bruges til at lave varme.",
            "Se først, om tingen kan bruges eller materialet genanvendes.",
            OttoPose.Standing, Mirrored: true),
        new("Bortskaffelse", "🗑️", "#9b5934",
            "Affaldet kan ikke udnyttes og ender som sidste løsning.",
            "Særligt affald kan kræve sikker deponering.",
            "Prøv altid de andre trin først.",
            OttoPose.Waving),
    ];
}
