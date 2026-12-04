using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class SaveWasteHierarchyHandler(IPageContentRepository repository) : ISaveWasteHierarchyHandler
{
    public async Task HandleAsync(WasteHierarchySaveCommand command)
    {
        // Domænet tjekker reglerne for hvert trin (fx at farven er gyldig)
        var steps = (command.Steps ?? [])
            .Select(s => new WasteStep(s.Title, s.Icon, s.Color, s.Description, s.Example, s.OttoTip, s.Pose, s.Mirrored))
            .ToList();

        var existing = await repository.GetByKeyAsync(PageContent.WasteHierarchyKey);
        var content = existing ?? PageContent.Create(PageContent.WasteHierarchyKey);

        // Kladde eller udgivelse, se PageContent
        content.SetWasteHierarchy(steps, command.AsDraft);

        if (existing is null)
            await repository.CreateAsync(content);
        else
            await repository.UpdateAsync(content);
    }
}
