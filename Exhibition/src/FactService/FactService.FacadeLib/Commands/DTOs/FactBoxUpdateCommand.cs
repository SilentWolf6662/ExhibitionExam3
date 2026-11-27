namespace FactService.FacadeLib.Commands.DTOs;

public record FactBoxUpdateCommand(Guid Id, string Title, string Content);