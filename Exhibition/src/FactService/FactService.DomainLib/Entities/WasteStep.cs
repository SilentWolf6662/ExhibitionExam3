using System.Text.RegularExpressions;
using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

/// <summary>
/// Ét trin i affaldshierarkiet. Trinnets nummer er dets plads i listen (1 = bedste løsning).
/// OttoTip, Pose og Mirrored er det, Otto siger og gør, når gæsten trykker på trinnet
/// </summary>
public partial record WasteStep
{
    public string Title { get; }
    public string Icon { get; }
    public string Color { get; }
    public string Description { get; }
    public string Example { get; }
    public string OttoTip { get; }
    public string Pose { get; }
    public bool Mirrored { get; }

    public WasteStep(string title, string icon, string color, string description,
                     string example, string ottoTip, string pose, bool mirrored)
    {
        Title = Required(title, "Et trin skal have en titel");
        Icon = Required(icon, "Et trin skal have et ikon");
        Description = Required(description, "Et trin skal have en beskrivelse");
        Example = Required(example, "Et trin skal have et eksempel");
        OttoTip = Required(ottoTip, "Et trin skal have et tip fra Otto");

        // Farven bruges direkte i sidens CSS, så kun "#rrggbb" er tilladt
        color = color?.Trim() ?? "";
        if (!HexColor().IsMatch(color))
            throw new DomainException("Farven skal skrives som #rrggbb, fx #19763f");
        Color = color;

        Pose = OttoPoses.Validate(pose);
        Mirrored = mirrored;
    }

    private static string Required(string? value, string message) =>
        string.IsNullOrWhiteSpace(value) ? throw new DomainException(message) : value.Trim();

    [GeneratedRegex("^#[0-9a-fA-F]{6}$")]
    private static partial Regex HexColor();
}
