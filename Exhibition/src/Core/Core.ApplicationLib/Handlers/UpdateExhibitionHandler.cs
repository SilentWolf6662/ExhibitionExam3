using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;

namespace Core.ApplicationLib.Handlers;

public class UpdateExhibitionHandler(IExhibitionRepository repository) : IUpdateExhibitionHandler
{
    public async Task HandleAsync(ExhibitionUpdateCommand command)
    {
        var exhibition = await repository.GetByIdAsync(command.id)
            ?? throw new NotFoundException("Udstillingen findes ikke");

        // Domænet tjekker reglerne (fx at titel er påkrævet)
        exhibition.Update(command.title, command.description);

        await repository.UpdateAsync(exhibition);
    }
}
