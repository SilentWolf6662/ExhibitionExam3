namespace FactService.FacadeLib.Commands.DTOs;

public record FactBoxCreateCommand(Guid FactPageId, string Title, string Content);