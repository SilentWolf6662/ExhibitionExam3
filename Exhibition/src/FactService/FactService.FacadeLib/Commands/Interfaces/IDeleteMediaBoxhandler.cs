using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IDeleteMediaBoxHandler
    {
        Task HandleAsync(MediaBoxDeleteCommand command);
    }
}