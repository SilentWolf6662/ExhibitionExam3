using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class DeleteFactBoxHandler(IFactBoxRepository factBoxes, IFactPageRepository factPages) : IDeleteFactBoxHandler
{
    public async Task HandleAsync(FactBoxDeleteCommand command)
    {
        // Hent factBox og factPage
        var factBox = await factBoxes.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("FactBox findes ikke");
        var factPage = await factPages.GetByIdAsync(factBox.FactPageId)
                   ?? throw new NotFoundException("FactPage findes ikke");

        // Faktasiden fjerner faktaboksen
        factPage.RemoveFactBox(factBox.Id);

        await factPages.UpdateAsync(factPage);
    }
}