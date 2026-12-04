using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Text.Json;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IFactPageQueries.
/// Erstattes af en EF Core-version (MariaDB/MySQL) ved kun at skifte registreringen i InfrastructureDI.
/// </summary>
public class RedisFactPageQueryHandlerImpl(IConnectionMultiplexer redis) : IFactPageQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<FactPageDto>> GetAllAsync() =>
        (await GetAllHashesAsync())
            .Select(ToDto)
            .ToList();

    public async Task<FactPageDto?> GetFactPageByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.FactPage(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    // Redis kan ikke søge i felter, så alle fact pages hentes og filtreres her. Fint til den midlertidige løsning
    public async Task<IReadOnlyList<FactPageDto>> GetFactPagesByExhibitionIdAsync(Guid id) =>
        (await GetAllHashesAsync())
            .Where(h => GetExhibitionIds(h).Contains(id))
            .Select(ToDto)
            .ToList();

    



    private async Task<HashEntry[][]> GetAllHashesAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.FactPageIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.FactPage(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes.Where(h => h.Length > 0).ToArray();
    }

    private static List<Guid> GetExhibitionIds(HashEntry[] hash)
    {
        var json = hash.FirstOrDefault(e => e.Name == RedisKeys.FactPageFields.ExhibitionIds).Value;

        return json.IsNullOrEmpty ? [] : JsonSerializer.Deserialize<List<Guid>>(json.ToString()) ?? [];
    }

    private static FactPageDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new FactPageDto(
            Guid.Parse(fields[RedisKeys.FactPageFields.Id]),
            fields[RedisKeys.FactPageFields.Title],
            GetExhibitionIds(hash),
            GetButtons(fields),
            RedisFactPageLookup.ParentId(fields),
            RedisFactPageLookup.IsPublished(fields),
            RedisFactPageLookup.Published(fields)?.Title);
    }

    // Faktasider gemt før knapperne kom til har ikke feltet
    private static List<FactPageButtonDto> GetButtons(Dictionary<string, string> fields) =>
        fields.TryGetValue(RedisKeys.FactPageFields.ExhibitionButtons, out var json) && !string.IsNullOrEmpty(json)
            ? JsonSerializer.Deserialize<List<FactPageButtonDto>>(json) ?? []
            : [];
}