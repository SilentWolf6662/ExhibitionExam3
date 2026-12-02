using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IUpdateMediaBoxHandler
    {
        Task HandleAsync(MediaBoxUpdateCommand command);
    }
}