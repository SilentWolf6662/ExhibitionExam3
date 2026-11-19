using Exhibition.SharedKernelLib.Exceptions;

namespace Core.DomainLib.Entities;

// En faktaboks med tekst, ejet af en udstilling
public class FactBox
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;

    private readonly List<SubFactBox> _subFactBoxes = new();
    // Udefra kan listen læses, men ikke ændres
    public IReadOnlyList<SubFactBox> SubFactBoxes => _subFactBoxes.AsReadOnly();

    private FactBox() { } // Til EF Core

    // Så kun factbox kan oprette sig selv
    private FactBox(string title, string content)
    {
        Id = Guid.NewGuid();
        Update(title, content);
    }

    public static FactBox Create(string title, string content)
    {
        var factBox = new FactBox(title, content);
        return factBox;
    }

    // Bruges både ved oprettelse og når admin retter teksten
    public void Update(string title, string content)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("En faktaboks skal have en titel");

        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("En faktaboks skal have en tekst");

        Title = title.Trim();
        Content = content.Trim();
    }

    public SubFactBox AddSubFactBox(string? context, string? mediaUrl)
    {
        var subFactBox = new SubFactBox(context, mediaUrl);
        _subFactBoxes.Add(subFactBox);
        return subFactBox;
    }

    public void RemoveSubFactBox(Guid subFactBoxId)
    {
        if (_subFactBoxes.RemoveAll(s => s.Id == subFactBoxId) == 0)
            throw new DomainException("Sub-faktaboksen findes ikke");
    }

    public SubFactBox GetSubFactBox(Guid subFactBoxId) =>
        _subFactBoxes.FirstOrDefault(s => s.Id == subFactBoxId)
        ?? throw new DomainException("Sub-faktaboksen findes ikke");
}
