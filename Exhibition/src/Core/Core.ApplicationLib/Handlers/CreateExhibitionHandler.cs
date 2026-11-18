using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;

namespace Core.ApplicationLib.Handlers;

using Core.DomainLib.Entities;
// Placeholder - erstattes med faktisk kode
public class CreateExhibitionHandler() : ICreateExhibitionHandler
{
    public Task HandleAsync(ExhibitionCreateCommand command)
    {
        var exhibition = Exhibition.Create(command.title, command.description ?? string.Empty);
        return Task.CompletedTask;
    }
}