using Core.ApplicationLib.Repositories;
using Core.InfrastructureLib.Persistence;

namespace Core.InfrastructureLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// EF Core-implementering af IExhibitionRepository (MySQL/MariaDB)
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

    public async Task UpdateAsync(Exhibition exhibition) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(Exhibition exhibition)
    {
        db.Exhibitions.Remove(exhibition);
        await db.SaveChangesAsync();
    }
}
