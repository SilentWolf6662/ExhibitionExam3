using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;

namespace Core.ApplicationLib.Handlers;

public class DeleteAdministratorHandler(IAdministratorRepository repository) : IDeleteAdministratorHandler
{
    public async Task HandleAsync(AdministratorDeleteCommand command)
    {
        // Ellers kan man låse sig selv ude midt i arbejdet
        if (command.Id == command.CurrentAdministratorId)
            throw new DomainException("Du kan ikke slette dig selv");

        var administrator = await repository.GetByIdAsync(command.Id)
                            ?? throw new NotFoundException("Administratoren findes ikke");

        // Der skal altid være mindst én, der kan logge ind
        if ((await repository.GetAllAsync()).Count <= 1)
            throw new DomainException("Den sidste administrator kan ikke slettes");

        await repository.DeleteAsync(administrator);
    }
}
