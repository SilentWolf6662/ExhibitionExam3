namespace FactService.FacadeLib.Commands.DTOs;

// Slot = null fjerner knappen
public record SetFactPageButtonCommand(Guid FactPageId, Guid ExhibitionId, int? Slot, string? Text);
