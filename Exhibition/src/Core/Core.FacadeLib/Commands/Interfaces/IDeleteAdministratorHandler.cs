using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces;

public interface IDeleteAdministratorHandler
{
    // Kaster DomainException ved forsøg på at slette sig selv eller den sidste administrator
    Task HandleAsync(AdministratorDeleteCommand command);
}
