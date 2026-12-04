using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IDiscardPageContentDraftHandler
    {
        // Sletter kladden. Det udgivne indhold er uændret. Kaster NotFoundException hvis siden ingen kladde har
        Task HandleAsync(PageContentDiscardDraftCommand command);
    }
}
