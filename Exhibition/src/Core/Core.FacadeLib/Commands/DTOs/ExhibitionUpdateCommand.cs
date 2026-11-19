namespace Core.FacadeLib.Commands.DTOs
{
    public record ExhibitionUpdateCommand(Guid Id, string Title, string? Description);
}
