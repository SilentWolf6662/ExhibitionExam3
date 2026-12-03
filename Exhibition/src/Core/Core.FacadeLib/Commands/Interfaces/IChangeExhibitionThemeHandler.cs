using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces;

public interface IChangeExhibitionThemeHandler
{
    // Kaster NotFoundException hvis udstillingen ikke findes, DomainException ved et ugyldigt tema
    Task HandleAsync(ExhibitionThemeCommand command);
}
