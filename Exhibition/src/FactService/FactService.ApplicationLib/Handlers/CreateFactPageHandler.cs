using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class CreateFactPageHandler(IFactPageRepository _factpages) : ICreateFactPageHandler
{
    public async Task<Guid> HandleAsync(FactPageCreateCommand command)
    {
        var factPage = FactPage.Create(
            command.Title,
            command.FactBoxes.Select(q => new NewFactBox(q.Title, q.Content))
            );

        await _factpages.CreateAsync(factPage);

        return factPage.Id;
    }
}
