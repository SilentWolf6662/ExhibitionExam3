namespace FactService.FacadeLib.Queries.DTOs
{
    // Fakta-knappen en faktaside har på en udstillings startside (Slot 1 eller 2)
    public record FactPageButtonDto(Guid ExhibitionId, int Slot, string Text);
}
