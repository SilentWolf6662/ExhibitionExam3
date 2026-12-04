namespace FactService.DomainLib.Entities;

// Den udgivne udgave af en faktaside: det gæsterne ser, indtil admin udgiver igen.
// Admin retter i selve faktasiden og dens bokse (kladden), så gæsterne ikke ser halve ændringer.
// Kun indholdet (titel og bokse) har en kladde. Fakta-knapper, undersider og udstillinger gælder med det samme
public record PublishedFactPage(string Title, IReadOnlyList<PublishedFactBox> FactBoxes, IReadOnlyList<PublishedMediaBox> MediaBoxes)
{
    // Samme tekster, billeder og rækkefølge
    public bool HasSameContentAs(PublishedFactPage other) =>
        Title == other.Title
        && FactBoxes.SequenceEqual(other.FactBoxes)
        && MediaBoxes.SequenceEqual(other.MediaBoxes);
}

public record PublishedFactBox(Guid Id, string? Title, string? Content);

public record PublishedMediaBox(Guid Id, string? Context, string? MediaUrl);
