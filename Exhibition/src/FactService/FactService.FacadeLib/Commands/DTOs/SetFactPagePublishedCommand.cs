namespace FactService.FacadeLib.Commands.DTOs;

// IsPublished = true udgiver (gæsterne ser den), false gør den til en kladde igen
public record SetFactPagePublishedCommand(Guid FactPageId, bool IsPublished);
