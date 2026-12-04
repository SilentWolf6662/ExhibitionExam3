using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ISaveWasteHierarchyHandler
    {
        // Opretter indholdet første gang, ellers overskrives det. Kaster DomainException ved ugyldigt indhold
        Task HandleAsync(WasteHierarchySaveCommand command);
    }
}
