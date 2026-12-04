namespace FactService.FacadeLib.Commands.DTOs;

// ParentFactPageId = null gør faktasiden til en almindelig faktaside igen
public record SetFactPageParentCommand(Guid FactPageId, Guid? ParentFactPageId);
