namespace Core.FacadeLib.Commands.DTOs
{
    public record ExhibitionUpdateCommand(Guid id, string title, string? description);
}
