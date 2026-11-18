using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Entities;

// Aggregate root, faktabokse og sub-faktabokse ændres kun gennem udstillingen
public class Exhibition
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    private readonly List<FactBox> _factBoxes = new();
    // Udefra kan listen læses, men ikke ændres
    public IReadOnlyList<FactBox> FactBoxes => _factBoxes.AsReadOnly();

    // Quizzer kobles på i QuizService (Quiz.ExhibitionIds), ikke her

    private Exhibition() { } // Til EF Core

    public Exhibition(string title, string? description = null)
    {
        Id = Guid.NewGuid();
        Update(title, description);
    }

    // Bruges både ved oprettelse og når admin retter udstillingen
    public void Update(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("En udstilling skal have en titel");

        Title = title.Trim();
        Description = description?.Trim() ?? string.Empty;
    }

    // Faktabokse oprettes gennem udstillingen, så den ejer dem
    public FactBox AddFactBox(string title, string content)
    {
        var factBox = new FactBox(title, content);
        _factBoxes.Add(factBox);
        return factBox;
    }

    public void UpdateFactBox(Guid factBoxId, string title, string content) =>
        GetFactBox(factBoxId).Update(title, content);

    // Kaster hvis faktaboksen ikke findes, så fejl ikke bliver skjult
    public void RemoveFactBox(Guid factBoxId)
    {
        if (_factBoxes.RemoveAll(f => f.Id == factBoxId) == 0)
            throw new DomainException("Faktaboksen findes ikke i udstillingen");
    }

    // Sub-faktabokse ændres også gennem udstillingen, via den rigtige faktaboks
    public SubFactBox AddSubFactBox(Guid factBoxId, string? context, string? mediaUrl) =>
        GetFactBox(factBoxId).AddSubFactBox(context, mediaUrl);

    public void UpdateSubFactBox(Guid factBoxId, Guid subFactBoxId, string? context, string? mediaUrl) =>
        GetFactBox(factBoxId).GetSubFactBox(subFactBoxId).Update(context, mediaUrl);

    public void RemoveSubFactBox(Guid factBoxId, Guid subFactBoxId) =>
        GetFactBox(factBoxId).RemoveSubFactBox(subFactBoxId);

    public FactBox GetFactBox(Guid factBoxId) =>
        _factBoxes.FirstOrDefault(f => f.Id == factBoxId)
        ?? throw new DomainException("Faktaboksen findes ikke i udstillingen");
}
