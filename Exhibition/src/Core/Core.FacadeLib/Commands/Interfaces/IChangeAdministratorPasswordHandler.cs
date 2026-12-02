using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces;

public interface IChangeAdministratorPasswordHandler
{
    // Kaster NotFoundException hvis administratoren ikke findes, DomainException hvis adgangskoden er for kort
    Task HandleAsync(AdministratorChangePasswordCommand command);
}
