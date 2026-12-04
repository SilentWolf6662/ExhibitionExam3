using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces
{
    public interface ICreateExhibitionHandler
    {
        // Returnerer Id på den nye udstilling
        Task<Guid> HandleAsync(ExhibitionCreateCommand command);
    }
}
