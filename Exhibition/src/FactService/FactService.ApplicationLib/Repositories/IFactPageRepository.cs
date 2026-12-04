using FactService.DomainLib.Entities;

namespace FactService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer FactPages. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IFactPageRepository
{
    Task CreateAsync(FactPage factPage);

    // Returnerer null hvis FactPage ikke findes
    Task<FactPage?> GetByIdAsync(Guid id);

    // true hvis en anden faktaside har faktasiden som forside (se FactPage.SetParent)
    Task<bool> HasSubpagesAsync(Guid factPageId);

    Task UpdateAsync(FactPage factPage);

    Task DeleteAsync(FactPage factPage);
}