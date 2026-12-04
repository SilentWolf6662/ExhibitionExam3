using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface IResetPageContentHandler
    {
        // Sletter det gemte indhold, så siden viser standard-indholdet igen. Gør intet, hvis intet er gemt
        Task HandleAsync(PageContentResetCommand command);
    }
}
