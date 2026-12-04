namespace FactService.FacadeLib.Queries.DTOs
{
    // Buttons: fakta-knapperne faktasiden har på udstillingernes startsider.
    // ParentFactPageId: forsiden, hvis faktasiden er en underside (ellers null). IsPublished: false = kladde.
    // PublishedTitle: titlen i den udgivne udgave (null = som Title)
    public record FactPageDto(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds, IReadOnlyList<FactPageButtonDto> Buttons,
                              Guid? ParentFactPageId = null, bool IsPublished = true,
                              string? PublishedTitle = null);
}
