using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class LinkFactPageToExhibitionHandler(IFactPageRepository repository) : ILinkFactPageToExhibitionHandler
{
    public async Task HandleAsync(LinkFactPageToExhibitionCommand command)
    {
        var factPage = await repository.GetByIdAsync(command.FactPageId)
                   ?? throw new NotFoundException("Faktasiden findes ikke");

        // Domænet afviser tomt id og dobbelt kobling
        factPage.LinkToExhibition(command.ExhibitionId);

        await repository.UpdateAsync(factPage);
    }
}
