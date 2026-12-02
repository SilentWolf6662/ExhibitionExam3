namespace Core.ApplicationLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// Gemmer udstillinger. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IExhibitionRepository
{
    Task AddAsync(Exhibition exhibition);

    // Returnerer null hvis udstillingen ikke findes
    Task<Exhibition?> GetByIdAsync(Guid id);

    Task UpdateAsync(Exhibition exhibition);

    Task DeleteAsync(Exhibition exhibition);
}
