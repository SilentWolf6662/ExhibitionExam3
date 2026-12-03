using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;
using Core.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.InfrastructureLib.QueryHandlers;

/// <summary>
/// EF Core-implementering af IExhibitionQueries (MySQL).
/// Læser kun, så AsNoTracking og projektion direkte til DTO (henter kun de kolonner der skal bruges).
/// </summary>
public class EfExhibitionQueryHandlerImpl(CoreDbContext db) : IExhibitionQueries
{
    public async Task<IReadOnlyList<ExhibitionDto>> GetAllAsync() =>
        await db.Exhibitions
            .AsNoTracking()
            .Select(e => new ExhibitionDto(e.Id, e.Title, e.Description, e.Theme))
            .ToListAsync();

    public async Task<ExhibitionDto?> GetByIdAsync(Guid id) =>
        await db.Exhibitions
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new ExhibitionDto(e.Id, e.Title, e.Description, e.Theme))
            .FirstOrDefaultAsync();
}
