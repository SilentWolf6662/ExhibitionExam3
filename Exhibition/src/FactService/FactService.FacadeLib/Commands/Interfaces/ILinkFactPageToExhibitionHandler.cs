using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ILinkFactPageToExhibitionHandler
    {
        // Kaster NotFoundException hvis faktasiden ikke findes
        Task HandleAsync(LinkFactPageToExhibitionCommand command);
    }
}
