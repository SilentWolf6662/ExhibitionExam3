using Core.ApplicationLib.Repositories;
using Core.InfrastructureLib.Persistence;
using Exhibition.SharedKernelLib.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Core.InfrastructureLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// EF Core-implementering af IExhibitionRepository (MySQL)
/// </summary>
public class EfExhibitionRepositoryImpl(CoreDbContext db) : IExhibitionRepository
{
    public async Task AddAsync(Exhibition exhibition)
    {
        db.Exhibitions.Add(exhibition);
        await db.SaveChangesAsync();
    }

    // Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<Exhibition?> GetByIdAsync(Guid id) =>
        await db.Exhibitions.FindAsync(id);

    // Versionen tælles op, og EF gemmer kun hvis den i databasen stadig er den hentede (se ExhibitionConfiguration)
    public async Task UpdateAsync(Exhibition exhibition)
    {
        db.Entry(exhibition).Property(e => e.Version).CurrentValue++;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException("Udstillingen er ændret eller slettet af en anden. Hent den igen og prøv igen");
        }
    }

    public async Task DeleteAsync(Exhibition exhibition)
    {
        db.Exhibitions.Remove(exhibition);
        await db.SaveChangesAsync();
    }
}
