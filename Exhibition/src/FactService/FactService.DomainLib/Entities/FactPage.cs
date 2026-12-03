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

    public static FactPage Create(string title, IEnumerable<NewFactBox> newFactBoxes, IEnumerable<NewMediaBox> newMediaBoxes)
    {
        // Opret en tom liste og tilføj faktabokse ved oprettelse
        var factlist = newFactBoxes.ToList();
        var mediaList = newMediaBoxes.ToList();
        // En faktaside uden faktabokse kan ikke vises
        if (factlist.Count == 0 && mediaList.Count == 0)
            throw new DomainException("En faktaside skal have mindst en faktaboks eller medieboks");

        // Opret faktasiden med titel
        var factPage = new FactPage(title);

        // Tilføj faktabokse fra listen
        foreach (var fb in factlist)
            factPage.AddFactBox(fb);

        // Tilføj mediebokse fra listen
        foreach (var mb in mediaList)
            factPage.AddMediaBox(mb);

        return factPage;
    }

    // Tilføjer en ny faktaboks til faktasiden, men den gemmes først når faktasiden gemmes/er gemt
    public FactBox AddFactBox(NewFactBox data)
    {
        if (data == null)
            throw new DomainException("Ugyldigt faktaboks-data");

        // Ny faktaboks kommer altid sidst
        var factBox = new FactBox(Id, data.Title, data.Content);
        _factBoxes.Add(factBox);

        return factBox;
    }

    // Fjerner kun faktaboksen fra faktasiden, selve faktaboksen findes stadig (faktaboksen slettets hvis den ikke bruges på andre faktasider)
    public void RemoveFactBox(Guid factBoxId)
    {
        if (!ContainsFactBox(factBoxId))
            throw new DomainException("Faktaboksen findes ikke i denne faktaside");

        _factBoxes.RemoveAll(q => q.Id == factBoxId);
    }

    // Tilføjer en ny medieboks til faktasiden, men den gemmes først når faktasiden gemmes/er gemt
    public MediaBox AddMediaBox(NewMediaBox data)
    {
        if (data == null)
            throw new DomainException("Ugyldigt medieboks-data");

        var mediaBox = new MediaBox(Id, data.Context, data.MediaUrl);
        _mediaBoxes.Add(mediaBox);

        return mediaBox;
    }

    // Fjerner kun medieboksen fra faktasiden, selve medieboksen findes stadig (medieboksen slettets hvis den ikke bruges på andre faktasider)
    public void RemoveMediaBox(Guid mediaBoxId)
    {
        if (!ContainsMediaBox(mediaBoxId))
            throw new DomainException("Medieboksen findes ikke i denne faktaside");

        _mediaBoxes.RemoveAll(q => q.Id == mediaBoxId);
    }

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

    public bool ContainsMediaBox(Guid mediaBoxId) => _mediaBoxes.Any(q => q.Id == mediaBoxId);

    // En faktaside uden faktabokse kan ikke vises
    public bool CanBeShown => _factBoxes.Count > 0 || _mediaBoxes.Count > 0;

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
        if (!IsLinkedTo(exhibitionId))
            throw new DomainException("Faktasiden er ikke koblet til udstillingen");

        _factPageExhibitions.RemoveAll(e => e.ExhibitionId == exhibitionId);
    }
    
    public bool IsLinkedTo(Guid exhibitionId) => _factPageExhibitions.Any(e => e.ExhibitionId == exhibitionId);

    // Startsiden har to fakta-knapper (knap 1 og 2), som hver kan åbne én faktaside
    public const int ButtonSlots = 2;
    public const int MaxButtonTextLength = 40;

    // Vælger hvilken fakta-knap på udstillingens startside der åbner faktasiden, og knappens tekst.
    // slot = null fjerner knappen. At ingen anden faktaside har samme knap, sørger handleren for
    public void SetExhibitionButton(Guid exhibitionId, int? slot, string? text)
    {
        var link = _factPageExhibitions.FirstOrDefault(e => e.ExhibitionId == exhibitionId)
                   ?? throw new DomainException("Faktasiden er ikke koblet til udstillingen");

        if (slot is null)
        {
            link.SetButton(null, null);
            return;
        }

        if (slot < 1 || slot > ButtonSlots)
            throw new DomainException($"Knappen skal være 1 eller {ButtonSlots}");

        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Knappen skal have en tekst");

        if (text.Trim().Length > MaxButtonTextLength)
            throw new DomainException($"Knappens tekst må højst være {MaxButtonTextLength} tegn");

        link.SetButton(slot, text.Trim());
    }

    // Knappen faktasiden har på udstillingen. null hvis ingen
    public int? ButtonSlotOn(Guid exhibitionId) =>
        _factPageExhibitions.FirstOrDefault(e => e.ExhibitionId == exhibitionId)?.ButtonSlot;
}
