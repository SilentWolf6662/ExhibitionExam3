using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;

namespace Core.ApplicationLib.Handlers;

using Core.DomainLib.Entities;
public class CreateExhibitionHandler(IExhibitionRepository repository) : ICreateExhibitionHandler
{
    public async Task<Guid> HandleAsync(ExhibitionCreateCommand command)
    {
        var exhibition = Exhibition.Create(command.title, command.description);

        await repository.AddAsync(exhibition);

        return exhibition.Id;
    }
}
