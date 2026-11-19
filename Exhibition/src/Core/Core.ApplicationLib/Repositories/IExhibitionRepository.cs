namespace Core.ApplicationLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// Gemmer udstillinger. Implementeres i Infrastructure (Redis nu, EF Core/MariaDB senere)
/// </summary>
public interface IExhibitionRepository
{
    Task AddAsync(Exhibition exhibition);
}
