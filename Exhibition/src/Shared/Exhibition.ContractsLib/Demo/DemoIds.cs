namespace Exhibition.ContractsLib.Demo;

/// <summary>
/// Faste id'er til demo-data, som hver service opretter ved opstart, når dens database er tom (se DemoDataSeed i hver Api).
/// Id'erne er faste, så quizzer og faktasider i de andre services kan pege på de samme udstillinger.
/// Den første udstilling har samme id som Kiosk:ExhibitionId i Exhibition.Web/wwwroot/appsettings.json,
/// så skærmen virker med det samme på en tom database
/// </summary>
public static class DemoIds
{
    // ---------- Udstillinger (Core) ----------
    public static readonly Guid WasteJourney = Guid.Parse("e9d76a52-7565-425b-b6de-697e6e55962d");
    public static readonly Guid EverydayClimate = Guid.Parse("3f6a1c2e-8b4d-4f7a-9c1e-2a5b7d9e0f13");
    public static readonly Guid WaterCycle = Guid.Parse("8c2e4a71-5d3b-4e9f-a1c6-7b0d2f4e6a85");

    // ---------- Quizzer (QuizService). Bruges også af Core til demo-highscores ----------
    public static readonly Guid SortingQuiz = Guid.Parse("b41f7c3a-2e6d-4a98-8f15-3c7e9a1d5b62");
    public static readonly Guid ClimateQuiz = Guid.Parse("5a9e2d64-7c1b-4f3e-b826-9d4a0c7e1f38");
    public static readonly Guid WaterQuiz = Guid.Parse("d7c3a15e-9b28-4e6f-a4d1-0e5b8c2f7a96");
}
