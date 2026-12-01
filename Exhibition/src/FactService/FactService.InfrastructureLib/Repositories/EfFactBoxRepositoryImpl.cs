using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.Repositories;

public class EfFactBoxRepositoryImpl(FactServiceDbContext db) : IFactBoxRepository
{
    public async Task CreateAsync(FactBox factBox)
    {
        db.FactBoxes.Add(factBox);
        await db.SaveChangesAsync();
    }
    // Tracked og med svarmuligheder, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<FactBox?> GetByIdAsync(Guid id)
    {
        return await db.FactBoxes
            .Where(fb => fb.Id == id)
            .FirstOrDefaultAsync();
    }

    // Versionen tælles op, og EF gemmer kun hvis den i databasen stadig er den hentede (se QuestionConfiguration)
    public async Task UpdateAsync(FactBox factBox)
    {
        db.Entry(factBox).Property(e => e.Version).CurrentValue++;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException("Faktaboksen er ændret eller slettet af en anden. Hent det igen og prøv igen");
        }
    }
    public async Task DeleteAsync(FactBox factBox)
    {
        db.FactBoxes.Remove(factBox);
        await db.SaveChangesAsync();
    }
}