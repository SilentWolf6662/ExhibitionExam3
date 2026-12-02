using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces;

public interface ICreateAdministratorHandler
{
    // Kaster DomainException hvis brugernavnet er taget eller adgangskoden er for kort
    Task<Guid> HandleAsync(AdministratorCreateCommand command);
}
