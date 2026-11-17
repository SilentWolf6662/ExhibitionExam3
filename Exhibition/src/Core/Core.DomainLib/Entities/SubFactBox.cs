using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Entities;

// Ekstra tekst og/eller billede under en faktaboks
public class SubFactBox
{
    public Guid Id { get; private set; }
    public string? Context { get; private set; }
    public string? MediaUrl { get; private set; } // Sti til billede eller video

    private SubFactBox() { } // Til EF Core

    // Kun FactBox må oprette sub-faktabokse
    internal SubFactBox(string? context, string? mediaUrl)
    {
        Id = Guid.NewGuid();
        Update(context, mediaUrl);
    }

    // Begge felter er valgfrie, men en tom boks giver ikke mening
    internal void Update(string? context, string? mediaUrl)
    {
        if (string.IsNullOrWhiteSpace(context) && string.IsNullOrWhiteSpace(mediaUrl))
            throw new DomainException("En sub-faktaboks skal have tekst eller medie");

        Context = string.IsNullOrWhiteSpace(context) ? null : context.Trim();
        MediaUrl = string.IsNullOrWhiteSpace(mediaUrl) ? null : mediaUrl.Trim();
    }
}
