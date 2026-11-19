using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces
{
    public interface IUpdateExhibitionHandler
    {
        // Kaster NotFoundException hvis udstillingen ikke findes
        Task HandleAsync(ExhibitionUpdateCommand command);
    }
}
