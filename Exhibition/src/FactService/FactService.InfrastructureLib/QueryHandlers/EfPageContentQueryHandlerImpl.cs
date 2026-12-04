using FactService.DomainLib.Entities;
using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// EF Core-implementering af IPageContentQueries (MySQL/MariaDB). Henter kun den JSON-kolonne, der skal bruges
/// </summary>
public class EfPageContentQueryHandlerImpl(FactServiceDbContext db) : IPageContentQueries
{
    public async Task<IReadOnlyList<WasteStepDto>?> GetWasteHierarchyAsync(bool draft = false) =>
        PageContentJson.Read<WasteStepDto>(await GetJsonAsync(PageContent.WasteHierarchyKey, draft));

    public async Task<IReadOnlyList<MaterialJourneyDto>?> GetMaterialJourneysAsync(bool draft = false) =>
        PageContentJson.Read<MaterialJourneyDto>(await GetJsonAsync(PageContent.MaterialJourneysKey, draft));

    private Task<string?> GetJsonAsync(string key, bool draft) =>
        db.PageContents
            .AsNoTracking()
            .Where(p => p.Key == key)
            .Select(p => draft ? p.DraftJson : p.Json)
            .FirstOrDefaultAsync();
}
