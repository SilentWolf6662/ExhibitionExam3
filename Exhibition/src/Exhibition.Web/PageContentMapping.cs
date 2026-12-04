using Exhibition.ContractsLib.Content;
using Exhibition.Web.Services;

namespace Exhibition.Web;

/// <summary>
/// Oversætter mellem API'ets indhold (ContractsLib.Content) og sidernes egne typer (WasteStep, MaterialJourney).
/// API'et kender Ottos stilling som tekst ("Waving"), siderne bruger OttoPose
/// </summary>
public static class PageContentMapping
{
    // ---------- Affaldshierarki ----------

    public static WasteStep ToStep(this WasteStepContent c) =>
        new(c.Title, c.Icon, c.Color, c.Description, c.Example, c.OttoTip, ToPose(c.Pose), c.Mirrored);

    public static WasteStepContent ToContent(this WasteStep s) =>
        new(s.Title, s.Icon, s.Color, s.Description, s.Example, s.OttoTip, s.Pose.ToString(), s.Mirrored);

    // ---------- Hvad sker der med...? ----------

    public static MaterialJourney ToJourney(this MaterialJourneyContent c) =>
        new(c.Name, c.Emoji, (c.Lines ?? []).Select(ToLine).ToList());

    public static MaterialJourneyContent ToContent(this MaterialJourney j) =>
        new(j.Name, j.Emoji, j.Lines.Select(ToContent).ToList());

    public static OttoLine ToLine(this JourneyLineContent c) =>
        new(c.Text, c.Emoji, ToPose(c.Pose), c.Mirrored,
            c.Answers is { Count: > 0 } ? c.Answers.ToArray() : null, c.CorrectAnswer, c.Explanation);

    public static JourneyLineContent ToContent(this OttoLine l) =>
        new(l.Text, l.Emoji, l.Pose.ToString(), l.Mirrored, l.Answers, l.CorrectAnswer, l.Explanation);

    // Ukendt stilling (fx fra ældre data) giver Otto stående, så siden altid kan vises
    public static OttoPose ToPose(string? pose) =>
        Enum.TryParse<OttoPose>(pose, ignoreCase: true, out var result) ? result : OttoPose.Standing;
}
