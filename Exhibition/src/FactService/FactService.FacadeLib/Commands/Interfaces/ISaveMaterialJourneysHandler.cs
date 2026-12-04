using FactService.FacadeLib.Commands.DTOs;

namespace FactService.FacadeLib.Commands.Interfaces
{
    public interface ISaveMaterialJourneysHandler
    {
        // Opretter indholdet første gang, ellers overskrives det. Kaster DomainException ved ugyldigt indhold
        Task HandleAsync(MaterialJourneysSaveCommand command);
    }
}
