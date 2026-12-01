using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ICreateFactBoxHandler
    {
        // Returnerer Id på den nye faktaboks. Kaster NotFoundException hvis faktasiden ikke findes
        Task<Guid> HandleAsync(FactBoxCreateCommand command);
    }
}