using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.Repositories;

public class EfMediaBoxRepositoryImpl(FactServiceDbContext db) : IMediaBoxRepository
{
    public async Task CreateAsync(MediaBox mediaBox)
    {
        db.MediaBoxes.Add(mediaBox);
        await db.SaveChangesAsync();
    }
    // Tracked og med svarmuligheder, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<MediaBox?> GetByIdAsync(Guid id)
    {
        return await db.MediaBoxes
            .Where(mb => mb.Id == id)
            .FirstOrDefaultAsync();
    }

    // Versionen tælles op, og EF gemmer kun hvis den i databasen stadig er den hentede (se MediaBoxConfiguration)
    public async Task UpdateAsync(MediaBox mediaBox)
    {
        db.Entry(mediaBox).Property(e => e.Version).CurrentValue++;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException("Medieboksen er ændret eller slettet af en anden. Hent det igen og prøv igen");
        }
    }
    public async Task DeleteAsync(MediaBox mediaBox)
    {
        db.MediaBoxes.Remove(mediaBox);
        await db.SaveChangesAsync();
    }
}