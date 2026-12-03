namespace FactService.DomainLib.Entities;

// Kobler en faktaside til en udstilling i Core-servicen (kun Id, ingen fremmednøgle på tværs af services)
public class FactPageExhibition
{
    public Guid ExhibitionId { get; private set; }

    // Hvilken af udstillingens to fakta-knapper på startsiden der åbner faktasiden (1 eller 2). null = ingen knap
    public int? ButtonSlot { get; private set; }

    // Knappens tekst på startsiden. Kun sat sammen med ButtonSlot
    public string? ButtonText { get; private set; }

    private FactPageExhibition() { } // Til EF Core

    // Kun FactPage må oprette koblingen
    internal FactPageExhibition(Guid exhibitionId)
    {
        ExhibitionId = exhibitionId;
    }

    // Kun FactPage må sætte knappen, så reglerne i FactPage.SetExhibitionButton altid tjekkes
    internal void SetButton(int? slot, string? text)
    {
        ButtonSlot = slot;
        ButtonText = slot is null ? null : text;
    }
}
