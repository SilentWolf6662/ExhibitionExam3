using Core.ApplicationLib.Repositories;
using Core.ApplicationLib.Security;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;

namespace Core.ApplicationLib.Handlers;

// En logget ind administrator kan sætte en ny adgangskode for sig selv eller en kollega (fx hvis den er glemt)
public class ChangeAdministratorPasswordHandler(IAdministratorRepository repository, IPasswordHasher hasher) : IChangeAdministratorPasswordHandler
{
    public async Task HandleAsync(AdministratorChangePasswordCommand command)
    {
        // Samme regel som ved oprettelse (se CreateAdministratorHandler)
        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < CreateAdministratorHandler.MinPasswordLength)
            throw new DomainException($"Adgangskoden skal være mindst {CreateAdministratorHandler.MinPasswordLength} tegn");

        var administrator = await repository.GetByIdAsync(command.Id)
                            ?? throw new NotFoundException("Administratoren findes ikke");

        administrator.ChangePassword(hasher.Hash(command.Password));

        await repository.UpdateAsync(administrator);
    }
}
