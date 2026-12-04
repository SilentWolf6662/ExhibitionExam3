using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

// En faktaboks med tekst, ejet af en udstilling
public class FactBox
{
    public Guid Id { get; private set; }
    public Guid FactPageId { get; private set; } // Faktaboksen hører kun til denne faktaside
    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }
    public string? Title { get; private set; } = string.Empty;
    public string? Content { get; private set; } = string.Empty;

    private FactBox() { } // Til EF Core

    // FactBox Kan kun oprettes af FactPage, da den skal have en FactPageId
    internal FactBox(Guid factPageId, string? title, string? content)
    {
        Id = Guid.NewGuid();
        FactPageId = factPageId;
        Update(title, content);
    }

    // En faktaboks, der var slettet, oprettes igen med samme id, når en kladde kasseres (se FactPage.DiscardChanges)
    internal static FactBox Restore(Guid id, Guid factPageId) => new() { Id = id, FactPageId = factPageId };

    // Bruges både ved oprettelse og når admin retter teksten
    public void Update(string? title, string? content)
    {
        if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(content))
            throw new DomainException("En faktaboks skal have en overskrift eller en tekst");

        // De nye værdier (title/content) tjekkes, ikke de gamle (Title/Content)
        Title = string.IsNullOrWhiteSpace(title) ? null : title.Trim();
        Content = string.IsNullOrWhiteSpace(content) ? null : content.Trim();
    }
}
