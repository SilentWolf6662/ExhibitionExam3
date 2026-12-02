namespace FactService.FacadeLib.Queries.DTOs
{
    // Buttons: fakta-knapperne faktasiden har på udstillingernes startsider
    public record FactPageDto(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds, IReadOnlyList<FactPageButtonDto> Buttons);
}
