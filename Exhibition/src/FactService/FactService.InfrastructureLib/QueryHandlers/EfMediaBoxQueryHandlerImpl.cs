using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// EF Core-implementering af IMediaBoxQueries (MySQL/MariaDB).
/// Læser kun, så AsNoTracking og projektion direkte til DTO (henter kun de kolonner der skal bruges).
/// </summary>
public class EfMediaBoxQueryHandlerImpl(FactServiceDbContext db) : IMediaBoxQueries
{
    public async Task<IReadOnlyList<MediaBoxDto>> GetAllAsync() =>
        await db.MediaBoxes
            .AsNoTracking()
            .Select(f => new MediaBoxDto(f.Id, f.Context ?? "", f.MediaUrl ?? ""))
            .ToListAsync();

    public async Task<MediaBoxDto?> GetMediaBoxByIdAsync(Guid id) =>
        await db.MediaBoxes
            .AsNoTracking()
            .Where(f => f.Id == id)
            .Select(f => new MediaBoxDto(f.Id, f.Context ?? "", f.MediaUrl ?? ""))
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<MediaBoxDto>> GetByFactPageIdAsync(Guid factPageId) =>
        await db.MediaBoxes
            .AsNoTracking()
            .Where(f => f.FactPageId == factPageId)
            .Select(f => new MediaBoxDto(f.Id, f.Context ?? "", f.MediaUrl ?? ""))
            .ToListAsync();
}