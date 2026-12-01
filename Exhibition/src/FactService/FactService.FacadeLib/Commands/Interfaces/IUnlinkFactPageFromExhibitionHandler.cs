using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IUnlinkFactPageFromExhibitionHandler
    {
        // Kaster NotFoundException hvis faktasiden ikke findes
        Task HandleAsync(UnlinkFactPageFromExhibitionCommand command);
    }
}
