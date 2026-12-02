using Core.ApplicationLib.Repositories;
using Core.ApplicationLib.Security;
using Core.FacadeLib.Commands.DTOs;
using Core.FacadeLib.Commands.Interfaces;

namespace Core.ApplicationLib.Handlers;

public class LoginAdministratorHandler(
    IAdministratorRepository repository,
    IPasswordHasher hasher,
    ITokenService tokens) : ILoginAdministratorHandler
{
    public async Task<LoginResultDto?> HandleAsync(AdministratorLoginCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Username) || string.IsNullOrEmpty(command.Password))
            return null;

        // Brugernavne gemmes med små bogstaver, så "Admin" og "admin" er den samme
        var administrator = await repository.GetByUsernameAsync(command.Username.Trim().ToLowerInvariant());

        // Samme svar ved forkert brugernavn og forkert adgangskode, så man ikke kan gætte brugernavne
        if (administrator is null || !hasher.Verify(command.Password, administrator.PasswordHash))
            return null;

        return tokens.CreateToken(administrator);
    }
}
