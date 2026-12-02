using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// EF Core-implementering af IFactBoxQueries (MySQL/MariaDB).
/// Læser kun, så AsNoTracking og projektion direkte til DTO (henter kun de kolonner der skal bruges).
/// </summary>
public class EfFactBoxQueryHandlerImpl(FactServiceDbContext db) : IFactBoxQueries
{
    public async Task<IReadOnlyList<FactBoxDto>> GetAllAsync() =>
        await db.FactBoxes
            .AsNoTracking()
            .Select(f => new FactBoxDto(f.Id, f.Title ?? "", f.Content ?? ""))
            .ToListAsync();

    public async Task<FactBoxDto?> GetFactBoxByIdAsync(Guid id) =>
        await db.FactBoxes
            .AsNoTracking()
            .Where(f => f.Id == id)
            .Select(f => new FactBoxDto(f.Id, f.Title ?? "", f.Content ?? ""))
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<FactBoxDto>> GetByFactPageIdAsync(Guid factPageId) =>
        await db.FactBoxes
            .AsNoTracking()
            .Where(f => f.FactPageId == factPageId)
            .Select(f => new FactBoxDto(f.Id, f.Title ?? "", f.Content ?? ""))
            .ToListAsync();
}