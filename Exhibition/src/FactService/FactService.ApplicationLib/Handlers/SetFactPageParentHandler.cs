using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class SetFactPageParentHandler(IFactPageRepository repository) : ISetFactPageParentHandler
{
    public async Task HandleAsync(SetFactPageParentCommand command)
    {
        var factPage = await repository.GetByIdAsync(command.FactPageId)
                       ?? throw new NotFoundException("Faktasiden findes ikke");

        var parent = command.ParentFactPageId is { } parentId
            ? await repository.GetByIdAsync(parentId) ?? throw new NotFoundException("Forsiden findes ikke")
            : null;

        // Faktasiden kender ikke sine undersider, så repository'et slår dem op. Domænet tjekker reglerne (kun ét niveau)
        factPage.SetParent(parent, await repository.HasSubpagesAsync(factPage.Id));

        await repository.UpdateAsync(factPage);
    }
}
