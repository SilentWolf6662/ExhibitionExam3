using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ISetFactPageParentHandler
    {
        // Kaster NotFoundException hvis faktasiden eller forsiden ikke findes, DomainException ved ugyldig kobling
        Task HandleAsync(SetFactPageParentCommand command);
    }
}
