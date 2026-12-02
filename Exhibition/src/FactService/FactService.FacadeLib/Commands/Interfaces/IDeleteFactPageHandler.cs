using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IDeleteFactPageHandler
    {
        Task HandleAsync(FactPageDeleteCommand command);
    }
}
