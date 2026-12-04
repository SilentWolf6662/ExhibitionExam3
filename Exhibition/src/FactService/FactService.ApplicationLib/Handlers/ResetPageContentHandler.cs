using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class ResetPageContentHandler(IPageContentRepository repository) : IResetPageContentHandler
{
    public async Task HandleAsync(PageContentResetCommand command)
    {
        if (!PageContent.Keys.Contains(command.Key))
            throw new NotFoundException("Siden findes ikke");

        // Intet gemt = siden viser allerede standard-indholdet
        var content = await repository.GetByKeyAsync(command.Key);
        if (content is not null)
            await repository.DeleteAsync(content);
    }
}
