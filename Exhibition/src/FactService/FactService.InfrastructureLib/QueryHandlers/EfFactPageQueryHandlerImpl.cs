using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// EF Core-implementering af IFactPageQueries (MySQL).
/// Læser kun, så AsNoTracking og projektion direkte til DTO (henter kun de kolonner der skal bruges).
/// </summary>
public class EfFactPageQueryHandlerImpl(FactServiceDbContext db) : IFactPageQueries
{
    public async Task<IReadOnlyList<FactPageDto>> GetAllAsync() =>
        await db.FactPages
            .AsNoTracking()
            .Select(q => new FactPageDto(q.Id, q.Title, q.FactPageExhibitions.Select(e => e.ExhibitionId).ToList(),
                q.FactPageExhibitions.Where(e => e.ButtonSlot != null)
                    .Select(e => new FactPageButtonDto(e.ExhibitionId, e.ButtonSlot!.Value, e.ButtonText!)).ToList()))
            .ToListAsync();

    public async Task<FactPageDto?> GetFactPageByIdAsync(Guid id) =>
        await db.FactPages
            .AsNoTracking()
            .Where(q => q.Id == id)
            .Select(q => new FactPageDto(q.Id, q.Title, q.FactPageExhibitions.Select(e => e.ExhibitionId).ToList(),
                q.FactPageExhibitions.Where(e => e.ButtonSlot != null)
                    .Select(e => new FactPageButtonDto(e.ExhibitionId, e.ButtonSlot!.Value, e.ButtonText!)).ToList()))
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<FactPageDto>> GetFactPagesByExhibitionIdAsync(Guid id) =>
        await db.FactPages
            .AsNoTracking()
            .Where(q => q.FactPageExhibitions.Any(e => e.ExhibitionId == id))
            .Select(q => new FactPageDto(q.Id, q.Title, q.FactPageExhibitions.Select(e => e.ExhibitionId).ToList(),
                q.FactPageExhibitions.Where(e => e.ButtonSlot != null)
                    .Select(e => new FactPageButtonDto(e.ExhibitionId, e.ButtonSlot!.Value, e.ButtonText!)).ToList()))
            .ToListAsync();
}
