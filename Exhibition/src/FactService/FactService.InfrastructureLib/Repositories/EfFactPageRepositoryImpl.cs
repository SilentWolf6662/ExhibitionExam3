using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IFactPageRepository (MySQL/MariaDB)
/// </summary>
public class EfFactPageRepositoryImpl(FactServiceDbContext db) : IFactPageRepository
{
    public async Task CreateAsync(FactPage factPage)
    {
        db.FactPages.Add(factPage);
        await db.SaveChangesAsync();
    }

    // Tracked og med faktabokse og mediebokse, da faktasiden ejer dem
    public async Task<FactPage?> GetByIdAsync(Guid id) =>
        await db.FactPages
            .Include(q => q.FactBoxes)
            .Include(q => q.MediaBoxes)
            .FirstOrDefaultAsync(q => q.Id == id);

    public Task<bool> HasSubpagesAsync(Guid factPageId) =>
        db.FactPages.AnyAsync(p => p.ParentFactPageId == factPageId);

    // Versionen tælles op, og EF gemmer kun hvis den i databasen stadig er den hentede (se FactPageConfiguration)
    public async Task UpdateAsync(FactPage factPage)
    {
        db.Entry(factPage).Property(e => e.Version).CurrentValue++;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException("Faktasiden er ændret eller slettet af en anden. Hent den igen og prøv igen");
        }
    }

    public async Task DeleteAsync(FactPage factPage)
    {
        db.FactPages.Remove(factPage);
        await db.SaveChangesAsync();
    }
}