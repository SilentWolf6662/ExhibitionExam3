using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;

namespace Core.ApplicationLib.Handlers;

public class ChangeExhibitionThemeHandler(IExhibitionRepository repository) : IChangeExhibitionThemeHandler
{
    public async Task HandleAsync(ExhibitionThemeCommand command)
    {
        var exhibition = await repository.GetByIdAsync(command.Id)
            ?? throw new NotFoundException("Udstillingen findes ikke");

        // Domænet tjekker navnet (tomt = standard-temaet)
        exhibition.ChangeTheme(command.Theme);

        await repository.UpdateAsync(exhibition);
    }
}
