using Core.ApplicationLib.Repositories;
using Core.DomainLib.Entities;
using Core.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IAdministratorRepository (MySQL/MariaDB)
/// </summary>
public class EfAdministratorRepositoryImpl(CoreDbContext db) : IAdministratorRepository
{
    public async Task AddAsync(Administrator administrator)
    {
        db.Administrators.Add(administrator);
        await db.SaveChangesAsync();
    }

    public async Task<Administrator?> GetByUsernameAsync(string username) =>
        await db.Administrators.FirstOrDefaultAsync(a => a.Username == username);

    public async Task<Administrator?> GetByIdAsync(Guid id) =>
        await db.Administrators.FirstOrDefaultAsync(a => a.Id == id);

    public async Task<IReadOnlyList<Administrator>> GetAllAsync() =>
        await db.Administrators.AsNoTracking().OrderBy(a => a.Username).ToListAsync();

    // Administratoren er hentet tracked, så EF selv finder ændringen
    public async Task UpdateAsync(Administrator administrator) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(Administrator administrator)
    {
        db.Administrators.Remove(administrator);
        await db.SaveChangesAsync();
    }
}
