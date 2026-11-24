using Core.DomainLib.Entities;

namespace Core.ApplicationLib.Repositories;

/// <summary>
/// Gemmer administratorer. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IAdministratorRepository
{
    Task AddAsync(Administrator administrator);

    // Returnerer null hvis brugernavnet ikke findes. Brugernavne gemmes med små bogstaver
    Task<Administrator?> GetByUsernameAsync(string username);
}
