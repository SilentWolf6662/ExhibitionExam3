using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

// En faktaside med faktabokse, koblet til en eller flere udstillinger
public class FactPage
{
    public Guid Id { get; private set; }

    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }

    public string Title { get; private set; } = string.Empty;

    private readonly List<FactBox> _factBoxes = new();

    // Koblingerne til faktabokse, bruges af EF Core til tabellen FactBoxes
    public IReadOnlyList<FactBox> FactBoxes => _factBoxes.AsReadOnly();

    private readonly List<MediaBox> _mediaBoxes = new();

    // Koblingerne til mediebokse, bruges af EF Core til tabellen MediaBoxes
    public IReadOnlyList<MediaBox> MediaBoxes => _mediaBoxes.AsReadOnly();

    private readonly List<FactPageExhibition> _factPageExhibitions = new();

    // Koblingerne til udstillinger, bruges af EF Core til tabellen FactPageExhibitions
    public IReadOnlyList<FactPageExhibition> FactPageExhibitions => _factPageExhibitions.AsReadOnly();

    // Id'er til udstillinger i Core-servicen, ikke objekter
    public IReadOnlyList<Guid> ExhibitionIds =>
        _factPageExhibitions.Select(e => e.ExhibitionId).ToList();

    private FactPage() { } // Til EF Core

    private FactPage(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("En faktaside skal have en titel");

        Id = Guid.NewGuid();
        Update(title);
    }

    public static FactPage Create(string title, IEnumerable<NewFactBox> newFactBoxes)
    {
        var list = newFactBoxes.ToList();
        if (list.Count == 0)
            throw new DomainException("En faktaside skal have mindst én faktaboks");

        var factPage = new FactPage(title);
        foreach (var fb in list)
            factPage.AddFactBox(fb);

        return factPage;
    }

    public FactBox AddFactBox(NewFactBox data)
    {
        if (data == null)
            throw new DomainException("Ugyldigt faktaboks-data");

        // Ny faktaboks kommer altid sidst
        var factBox = new FactBox(Id, data.Title, data.Content);
        _factBoxes.Add(factBox);

        return factBox;
    }

    // Fjerner kun faktaboksen fra faktasiden, selve faktaboksen findes stadig
    public void RemoveFactBox(Guid factBoxId)
    {
        if (!ContainsFactBox(factBoxId))
            throw new DomainException("Faktaboksen findes ikke i denne faktaside");

        _factBoxes.RemoveAll(q => q.Id == factBoxId);
    }

    //public void AddMediaBox(MediaBox mediaBox)
    //{
    //    if (mediaBox.Id == Guid.Empty)
    //        throw new DomainException("Ugyldigt medieboks-id");

    //    // Ny medieboks kommer altid sidst
    //    _mediaBoxes.Add(mediaBox);
    //}

    //public void RemoveMediaBox(Guid mediaBoxId)
    //{
    //    if (_mediaBoxes.RemoveAll(q => q.Id == mediaBoxId) == 0)
    //        throw new DomainException("Medieboksen findes ikke i denne faktaside");
    //}

    public void Update(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("En faktaside skal have en titel");

        Title = title.Trim();
    }

    public void Rename(string title)
    {
        // Samme regel som ved oprettelse
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("En faktaside skal have en titel");

        Title = title.Trim();
    }





    public bool ContainsFactBox(Guid factBoxId) => _factBoxes.Any(q => q.Id == factBoxId);

    // En faktaside uden faktabokse kan ikke vises
    public bool CanBeShown => _factBoxes.Count > 0;

    // Kobler faktasiden til en udstilling i Core-servicen
    public void LinkToExhibition(Guid exhibitionId)
    {
        if (exhibitionId == Guid.Empty)
            throw new DomainException("Ugyldigt udstillings-id");

        if (IsLinkedTo(exhibitionId))
            throw new DomainException("Faktasiden er allerede koblet til udstillingen");

        _factPageExhibitions.Add(new FactPageExhibition(exhibitionId));
    }

    // Fjerner kun koblingen, selve udstillingen findes stadig
    public void UnlinkFromExhibition(Guid exhibitionId)
    {
        if (_factPageExhibitions.RemoveAll(e => e.ExhibitionId == exhibitionId) == 0)
            throw new DomainException("Faktasiden er ikke koblet til udstillingen");
    }
    
    public bool IsLinkedTo(Guid exhibitionId) => _factPageExhibitions.Any(e => e.ExhibitionId == exhibitionId);
}
