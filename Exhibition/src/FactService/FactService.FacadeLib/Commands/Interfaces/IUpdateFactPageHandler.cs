using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateFactPageHandler
    {
        // Kaster NotFoundException hvis FactPage ikke findes
        Task HandleAsync(FactPageUpdateCommand command);
    }
}
