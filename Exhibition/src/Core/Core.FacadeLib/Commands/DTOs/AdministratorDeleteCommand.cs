namespace Core.FacadeLib.Commands.DTOs;

// CurrentAdministratorId: den der er logget ind (fra JWT), så man ikke kan slette sig selv
public record AdministratorDeleteCommand(Guid Id, Guid CurrentAdministratorId);
