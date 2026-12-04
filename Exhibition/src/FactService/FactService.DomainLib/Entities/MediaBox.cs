using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

// Ekstra tekst og/eller billede under en faktaboks
public class MediaBox
{
    public Guid Id { get; private set; }
    public Guid FactPageId { get; private set; } // Medieboksen hører kun til denne faktaside
    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }
    public string? Context { get; private set; } = string.Empty;
    public string? MediaUrl { get; private set; } = string.Empty; // Sti til billede eller video

    private MediaBox() { } // Til EF Core

    // Kun FactPage må oprette mediebokse
    internal MediaBox(Guid factpageId, string? context, string? mediaUrl)
    {
        Id = Guid.NewGuid();
        FactPageId = factpageId;
        Update(context, mediaUrl);
    }
    
    // En medieboks, der var slettet, oprettes igen med samme id, når en kladde kasseres (se FactPage.DiscardChanges)
    internal static MediaBox Restore(Guid id, Guid factPageId) => new() { Id = id, FactPageId = factPageId };

    public void Update(string? context, string? mediaUrl)
    {
        if (string.IsNullOrWhiteSpace(context) && string.IsNullOrWhiteSpace(mediaUrl))
            throw new DomainException("En medie-faktaboks skal have tekst eller medie");

        Context = string.IsNullOrWhiteSpace(context) ? null : context.Trim();
        MediaUrl = string.IsNullOrWhiteSpace(mediaUrl) ? null : mediaUrl.Trim();
    }
}
