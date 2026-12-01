namespace FactService.DomainLib.Entities;

// Kobler en faktaside til en udstilling i Core-servicen (kun Id, ingen fremmednøgle på tværs af services)
public class FactPageExhibition
{
    public Guid ExhibitionId { get; private set; }

    private FactPageExhibition() { } // Til EF Core

    // Kun FactPage må oprette koblingen
    internal FactPageExhibition(Guid exhibitionId)
    {
        ExhibitionId = exhibitionId;
    }
}
