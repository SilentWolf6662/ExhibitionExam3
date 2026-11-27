using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Commands.DTOs;
using FactService.FacadeLib.Commands.Interfaces;

namespace FactService.ApplicationLib.Handlers;

public class UpdateFactPageHandler(IFactPageRepository repository) : IUpdateFactPageHandler
{
    public async Task HandleAsync(FactPageUpdateCommand command)
    {
        var factPage = await repository.GetByIdAsync(command.Id)
                         ?? throw new NotFoundException("FactPage findes ikke");
        
        // Domænet tjekker reglerne (fx at titel er påkrævet)
        factPage.Update(command.Title);
        
        await repository.UpdateAsync(factPage);
    }
}
