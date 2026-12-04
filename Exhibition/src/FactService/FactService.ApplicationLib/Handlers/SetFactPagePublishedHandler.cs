using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class SetFactPagePublishedHandler(IFactPageRepository repository) : ISetFactPagePublishedHandler
{
    public async Task HandleAsync(SetFactPagePublishedCommand command)
    {
        var factPage = await repository.GetByIdAsync(command.FactPageId)
                       ?? throw new NotFoundException("Faktasiden findes ikke");

        if (command.IsPublished)
            factPage.Publish();
        else
            factPage.Unpublish();

        await repository.UpdateAsync(factPage);
    }
}
