using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IDeleteFactBoxHandler
    {
        Task HandleAsync(FactBoxDeleteCommand command);
    }
}