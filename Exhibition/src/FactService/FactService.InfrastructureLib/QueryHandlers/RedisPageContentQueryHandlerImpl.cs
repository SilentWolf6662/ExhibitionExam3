using FactService.DomainLib.Entities;
using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IPageContentQueries.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisPageContentQueryHandlerImpl(IConnectionMultiplexer redis) : IPageContentQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<WasteStepDto>?> GetWasteHierarchyAsync(bool draft = false) =>
        PageContentJson.Read<WasteStepDto>(await GetJsonAsync(PageContent.WasteHierarchyKey, draft));

    public async Task<IReadOnlyList<MaterialJourneyDto>?> GetMaterialJourneysAsync(bool draft = false) =>
        PageContentJson.Read<MaterialJourneyDto>(await GetJsonAsync(PageContent.MaterialJourneysKey, draft));

    private async Task<string?> GetJsonAsync(string key, bool draft)
    {
        var field = draft ? RedisKeys.PageContentFields.DraftJson : RedisKeys.PageContentFields.Json;
        var json = await _db.HashGetAsync(RedisKeys.PageContent(key), field);
        return json.IsNullOrEmpty ? null : json.ToString();
    }
}
