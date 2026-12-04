using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class DiscardFactPageChangesHandler(IFactPageRepository repository) : IDiscardFactPageChangesHandler
{
    public async Task HandleAsync(DiscardFactPageChangesCommand command)
    {
        var factPage = await repository.GetByIdAsync(command.FactPageId)
                       ?? throw new NotFoundException("Faktasiden findes ikke");

        // Domænet sætter titel og bokse tilbage. Repository'et gemmer boksene sammen med faktasiden
        factPage.DiscardChanges();

        await repository.UpdateAsync(factPage);
    }
}
