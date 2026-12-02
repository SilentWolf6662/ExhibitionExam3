using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces;

public interface ILoginAdministratorHandler
{
    // Returnerer null ved forkert brugernavn eller adgangskode
    Task<LoginResultDto?> HandleAsync(AdministratorLoginCommand command);
}
