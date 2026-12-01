using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class UnlinkFactPageFromExhibitionHandler(IFactPageRepository repository) : IUnlinkFactPageFromExhibitionHandler
{
    public async Task HandleAsync(UnlinkFactPageFromExhibitionCommand command)
    {
        var factPage = await repository.GetByIdAsync(command.FactPageId)
                   ?? throw new NotFoundException("Faktasiden findes ikke");

        // Domænet afviser hvis faktasiden ikke er koblet til udstillingen
        factPage.UnlinkFromExhibition(command.ExhibitionId);

        await repository.UpdateAsync(factPage);
    }
}
