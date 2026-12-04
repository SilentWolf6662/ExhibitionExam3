using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces;

public interface IDiscardFactPageChangesHandler
{
    // Kaster NotFoundException hvis faktasiden ikke findes, DomainException hvis den aldrig er udgivet
    Task HandleAsync(DiscardFactPageChangesCommand command);
}
