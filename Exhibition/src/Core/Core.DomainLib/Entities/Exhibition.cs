using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Entities;

// Aggregate root, faktabokse og sub-faktabokse ændres kun gennem udstillingen
public class Exhibition
{
    public Guid Id { get; private set; }
    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private readonly List<FactBox> _factBoxes = new();
    // Udefra kan listen læses, men ikke ændres
    public IReadOnlyList<FactBox> FactBoxes => _factBoxes.AsReadOnly();

    // Quizzer kobles på i QuizService (Quiz.ExhibitionIds), ikke her

    private Exhibition() { } // Til EF Core

    private Exhibition(string title, string? description = null)
    {
        Id = Guid.NewGuid();
        Update(title, description);
    }

    public static Exhibition Create(string title, string? description = null)
    {
        var exhibition = new Exhibition(title, description);
        return exhibition;
    }

    // Bruges både ved oprettelse og når admin retter udstillingen
    public void Update(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("En udstilling skal have en titel");

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
    }

    public FactBox GetFactBox(Guid factBoxId) =>
        _factBoxes.FirstOrDefault(f => f.Id == factBoxId)
        ?? throw new DomainException("Faktaboksen findes ikke i udstillingen");
}
