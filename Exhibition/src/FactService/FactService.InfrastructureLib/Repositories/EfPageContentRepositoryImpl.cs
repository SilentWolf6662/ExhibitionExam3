using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IPageContentRepository (MySQL/MariaDB)
/// </summary>
public class EfPageContentRepositoryImpl(FactServiceDbContext db) : IPageContentRepository
{
    public async Task CreateAsync(PageContent content)
    {
        db.PageContents.Add(content);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // To har gemt siden første gang på samme tid, så rækken findes allerede. Andre databasefejl kastes videre
            if (await ExistsAsync(content.Key))
                throw new ConcurrencyException("Siden er gemt af en anden imens. Hent den igen og prøv igen");

            throw;
        }
    }

    private Task<bool> ExistsAsync(string key) =>
        db.PageContents.AsNoTracking().AnyAsync(p => p.Key == key);

    public async Task<PageContent?> GetByKeyAsync(string key) =>
        await db.PageContents.FirstOrDefaultAsync(p => p.Key == key);

    // Versionen tælles op, og EF gemmer kun hvis den i databasen stadig er den hentede (se PageContentConfiguration)
    public async Task UpdateAsync(PageContent content)
    {
        db.Entry(content).Property(e => e.Version).CurrentValue++;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException("Siden er ændret af en anden imens. Hent den igen og prøv igen");
        }
    }

    public async Task DeleteAsync(PageContent content)
    {
        db.PageContents.Remove(content);
        await db.SaveChangesAsync();
    }
}
