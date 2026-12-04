using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces;

public interface ISetFactPagePublishedHandler
{
    // Kaster NotFoundException hvis faktasiden ikke findes
    Task HandleAsync(SetFactPagePublishedCommand command);
}
