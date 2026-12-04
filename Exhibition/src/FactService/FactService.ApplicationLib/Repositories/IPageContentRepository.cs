using FactService.DomainLib.Entities;

namespace FactService.ApplicationLib.Repositories;

/// <summary>
/// Gemmer indholdet på de faste sider. Implementeres i Infrastructure (Redis eller EF Core/MySQL)
/// </summary>
public interface IPageContentRepository
{
    Task CreateAsync(PageContent content);

    // Returnerer null hvis siden ikke har gemt indhold
    Task<PageContent?> GetByKeyAsync(string key);

    Task UpdateAsync(PageContent content);

    Task DeleteAsync(PageContent content);
}
