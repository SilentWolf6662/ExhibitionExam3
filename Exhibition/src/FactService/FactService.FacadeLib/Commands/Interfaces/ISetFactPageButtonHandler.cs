using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ISetFactPageButtonHandler
    {
        Task HandleAsync(SetFactPageButtonCommand command);
    }
}
