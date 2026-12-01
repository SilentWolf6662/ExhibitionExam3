namespace FactService.FacadeLib.Commands.DTOs;

public record UnlinkFactPageFromExhibitionCommand(Guid FactPageId, Guid ExhibitionId);
