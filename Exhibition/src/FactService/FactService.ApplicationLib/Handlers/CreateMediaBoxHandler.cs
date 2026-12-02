using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class CreateMediaBoxHandler(IFactPageRepository _factpages) : ICreateMediaBoxHandler
{
    public async Task<Guid> HandleAsync(MediaBoxCreateCommand command)
    {
        var factpage = await _factpages.GetByIdAsync(command.FactPageId)
                   ?? throw new NotFoundException("Faktasiden findes ikke");

        // Faktasiden opretter medieboksen, så det kun hører til faktasiden
        var mediabox = factpage.AddMediaBox(
            new NewMediaBox(command.Context, command.MediaUrl));

        await _factpages.UpdateAsync(factpage);

        return mediabox.Id;
    }
}
