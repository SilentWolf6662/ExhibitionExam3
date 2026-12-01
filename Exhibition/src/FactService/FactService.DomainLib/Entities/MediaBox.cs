using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

// Ekstra tekst og/eller billede under en faktaboks
public class MediaBox
{
    public Guid Id { get; private set; }
    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }
    public string? Context { get; private set; }
    public string? MediaUrl { get; private set; } // Sti til billede eller video

    private MediaBox() { } // Til EF Core

    // Kun FactBox må oprette sub-faktabokse
    internal MediaBox(string? context, string? mediaUrl)
    {
        Id = Guid.NewGuid();
        Update(context, mediaUrl);
    }

    // Begge felter er valgfrie, men en tom boks giver ikke mening
    public void Update(string? context, string? mediaUrl)
    {
        if (string.IsNullOrWhiteSpace(context) && string.IsNullOrWhiteSpace(mediaUrl))
            throw new DomainException("En medie-faktaboks skal have tekst eller medie");

        Context = string.IsNullOrWhiteSpace(context) ? null : context.Trim();
        MediaUrl = string.IsNullOrWhiteSpace(mediaUrl) ? null : mediaUrl.Trim();
    }
}
