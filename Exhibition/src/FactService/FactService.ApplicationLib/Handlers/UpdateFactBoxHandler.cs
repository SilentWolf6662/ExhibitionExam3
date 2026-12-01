using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class UpdateFactBoxHandler(IFactBoxRepository repository) : IUpdateFactBoxHandler
{
    public async Task HandleAsync(FactBoxUpdateCommand command)
    {
        var factBox = await repository.GetByIdAsync(command.Id)
                       ?? throw new NotFoundException("FactBox findes ikke");

        // Domænet tjekker reglerne (fx at teksten er påkrævet)
        factBox.Update(command.Title, command.Content);

        await repository.UpdateAsync(factBox);
    }
}