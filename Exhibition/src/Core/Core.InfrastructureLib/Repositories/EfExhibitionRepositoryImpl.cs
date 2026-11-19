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
}
