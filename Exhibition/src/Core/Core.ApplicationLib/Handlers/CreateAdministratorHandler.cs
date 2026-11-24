using Core.ApplicationLib.Repositories;
using Core.ApplicationLib.Security;
using Core.DomainLib.Entities;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;
using Exhibition.SharedKernelLib.Exceptions;

namespace Core.ApplicationLib.Handlers;

public class CreateAdministratorHandler(IAdministratorRepository repository, IPasswordHasher hasher) : ICreateAdministratorHandler
{
    private const int MinPasswordLength = 8;

    public async Task<Guid> HandleAsync(AdministratorCreateCommand command)
    {
        // Adgangskoden tjekkes her, da domænet kun ser det færdige hash
        if (string.IsNullOrWhiteSpace(command.Password) || command.Password.Length < MinPasswordLength)
            throw new DomainException($"Adgangskoden skal være mindst {MinPasswordLength} tegn");

        // Domænet tjekker brugernavnet (påkrævet, max 50 tegn) og gemmer det med små bogstaver
        var administrator = new Administrator(command.Username, hasher.Hash(command.Password));

        if (await repository.GetByUsernameAsync(administrator.Username) is not null)
            throw new DomainException("Brugernavnet er allerede taget");

        await repository.AddAsync(administrator);

        return administrator.Id;
    }
}
