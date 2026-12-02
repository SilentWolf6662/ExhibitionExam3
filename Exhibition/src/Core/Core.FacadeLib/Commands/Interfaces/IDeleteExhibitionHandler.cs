using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces
{
    public interface IDeleteExhibitionHandler
    {
        // Kaster NotFoundException hvis udstillingen ikke findes
        Task HandleAsync(ExhibitionDeleteCommand command);
    }
}
