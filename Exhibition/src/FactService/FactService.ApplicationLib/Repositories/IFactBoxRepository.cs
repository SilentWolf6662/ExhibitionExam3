using FactService.DomainLib.Entities;

namespace FactService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer FactBoxes. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IFactBoxRepository
{
    Task CreateAsync(FactBox factBox);

    // Returnerer null hvis factBox ikke findes
    Task<FactBox?> GetByIdAsync(Guid Id);

    Task UpdateAsync(FactBox factBox);

    Task DeleteAsync(FactBox factBox);
}
