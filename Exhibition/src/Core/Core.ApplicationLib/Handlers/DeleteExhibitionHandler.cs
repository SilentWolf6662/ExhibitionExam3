using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;

namespace Core.ApplicationLib.Handlers;

public class DeleteExhibitionHandler(IExhibitionRepository repository) : IDeleteExhibitionHandler
{
    public async Task HandleAsync(ExhibitionDeleteCommand command)
    {
        var exhibition = await repository.GetByIdAsync(command.id)
            ?? throw new NotFoundException("Udstillingen findes ikke");

        await repository.DeleteAsync(exhibition);
    }
}
