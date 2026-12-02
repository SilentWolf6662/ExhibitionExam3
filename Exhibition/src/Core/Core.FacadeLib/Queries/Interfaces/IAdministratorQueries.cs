using Core.FacadeLib.Queries.DTOs;

namespace Core.FacadeLib.Queries.Interfaces;

public interface IAdministratorQueries
{
    // Alle administratorer sorteret efter brugernavn
    Task<IReadOnlyList<AdministratorDto>> GetAllAsync();
}
