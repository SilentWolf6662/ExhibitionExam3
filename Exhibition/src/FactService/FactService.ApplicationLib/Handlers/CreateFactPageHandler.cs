using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

public class CreateFactPageHandler(IFactPageRepository repository) : ICreateFactPageHandler
{
    public async Task<Guid> HandleAsync(FactPageCreateCommand command)
    {
        var factPage = FactPage.Create(
            command.Title
            //command.FactBoxes.Select(q => new NewFactBox(q.Title, q.Content))
            );

        await repository.CreateAsync(factPage);

        return factPage.Id;
    }
}
