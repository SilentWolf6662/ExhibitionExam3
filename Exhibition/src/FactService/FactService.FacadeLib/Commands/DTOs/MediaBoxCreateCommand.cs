namespace FactService.FacadeLib.Commands.DTOs;

public record MediaBoxCreateCommand(Guid FactPageId, string Context, string MediaUrl);