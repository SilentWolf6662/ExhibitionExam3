using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateFactBoxHandler
    {
        Task HandleAsync(FactBoxUpdateCommand command);
    }
}