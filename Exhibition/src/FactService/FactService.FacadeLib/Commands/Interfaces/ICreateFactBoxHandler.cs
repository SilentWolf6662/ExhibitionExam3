using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ICreateFactBoxHandler
    {
        Task HandleAsync(FactBoxCreateCommand command);
    }
}