namespace FactService.FacadeLib.Queries.DTOs
{
    public record FactPageDto(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds);
}