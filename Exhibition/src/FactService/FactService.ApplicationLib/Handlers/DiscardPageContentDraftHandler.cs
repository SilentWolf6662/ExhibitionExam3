using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class DiscardPageContentDraftHandler(IPageContentRepository repository) : IDiscardPageContentDraftHandler
{
    public async Task HandleAsync(PageContentDiscardDraftCommand command)
    {
        var content = await repository.GetByKeyAsync(command.Key);
        if (content is null || !content.HasDraft)
            throw new NotFoundException("Siden har ingen kladde");

        content.DiscardDraft();

        // Var der kun en kladde (intet udgivet), er der intet tilbage at gemme
        if (content.IsEmpty)
            await repository.DeleteAsync(content);
        else
            await repository.UpdateAsync(content);
    }
}
