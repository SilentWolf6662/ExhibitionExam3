    using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ICreateMediaBoxHandler
    {
        Task<Guid> HandleAsync(MediaBoxCreateCommand command);
    }
}