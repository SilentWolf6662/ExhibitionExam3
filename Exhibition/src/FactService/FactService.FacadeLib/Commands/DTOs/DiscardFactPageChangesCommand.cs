namespace FactService.FacadeLib.Commands.DTOs;

// Kasserer kladden, så faktasiden igen er som den udgivne udgave
public record DiscardFactPageChangesCommand(Guid FactPageId);
