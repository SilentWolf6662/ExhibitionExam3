namespace Core.FacadeLib.Queries.DTOs
{
    // Theme: farvetemaet skærmen bruger for udstillingen
    public record ExhibitionDto(Guid Id, string Title, string? Description, string Theme);
}
