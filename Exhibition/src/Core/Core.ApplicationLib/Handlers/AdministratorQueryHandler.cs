using Core.ApplicationLib.Repositories;
using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;

namespace Core.ApplicationLib.Handlers;

// Listen over administratorer er lille, så den læses gennem repository'et (ingen egen Redis/EF-forespørgsel).
// Adgangskode-hashet sendes aldrig med
public class AdministratorQueryHandler(IAdministratorRepository repository) : IAdministratorQueries
{
    public async Task<IReadOnlyList<AdministratorDto>> GetAllAsync() =>
        (await repository.GetAllAsync())
            .Select(a => new AdministratorDto(a.Id, a.Username))
            .ToList();
}
