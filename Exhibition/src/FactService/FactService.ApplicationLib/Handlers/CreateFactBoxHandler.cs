using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class CreateFactBoxHandler(IFactPageRepository _factpages) : ICreateFactBoxHandler
{
    public async Task <Guid> HandleAsync(FactBoxCreateCommand command)
    {
        var factpage = await _factpages.GetByIdAsync(command.FactPageId)
                   ?? throw new NotFoundException("Faktasiden findes ikke");

        // Faktasiden opretter faktaboksen, så det kun hører til faktasiden
        var factbox = factpage.AddFactBox(
            new NewFactBox(command.Title, command.Content));

        await _factpages.UpdateAsync(factpage);

        return factbox.Id;
    }
}
