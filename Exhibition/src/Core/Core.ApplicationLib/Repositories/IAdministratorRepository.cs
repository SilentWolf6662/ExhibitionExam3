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

    // Returnerer null hvis administratoren ikke findes
    Task<Administrator?> GetByIdAsync(Guid id);

    Task<IReadOnlyList<Administrator>> GetAllAsync();

    // Gemmer en ændret adgangskode
    Task UpdateAsync(Administrator administrator);

    Task DeleteAsync(Administrator administrator);
}
