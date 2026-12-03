using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IFactBoxQueries.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisFactBoxQueryHandlerImpl(IConnectionMultiplexer redis) : IFactBoxQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<FactBoxDto>> GetAllAsync() =>
        (await GetAllHashesAsync())
            .Select(ToDto)
            .ToList();

    public async Task<FactBoxDto?> GetFactBoxByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.FactBox(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    public async Task<IReadOnlyList<FactBoxDto>> GetByFactPageIdAsync(Guid factPageId)
    {
        var ids = await _db.SetMembersAsync(RedisKeys.FactBoxIds);
        if (ids.Length == 0)
            return [];

        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.FactBox(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        // Kun factboxes hvor feltet FactPageId matcher
        // Bokse gemt før FactPageId kom med i hashen, findes via faktasidens liste
        var listed = await RedisFactPageLookup.BoxIdsOnPageAsync(_db, factPageId, RedisKeys.FactPageFields.FactBoxIds);

        var factPageIdText = factPageId.ToString();
        return hashes
            .Where(h => h.Any(e => e.Name == RedisKeys.FactBoxFields.FactPageId && e.Value == factPageIdText) ||
                        h.Any(e => e.Name == RedisKeys.FactBoxFields.Id && Guid.TryParse(e.Value.ToString(), out var id) && listed.Contains(id)))
            .Select(ToDto)
            .ToList();
    }





    private async Task<HashEntry[][]> GetAllHashesAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.FactBoxIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.FactBox(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes.Where(h => h.Length > 0).ToArray();
    }

    private static FactBoxDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new FactBoxDto(
            Guid.Parse(fields[RedisKeys.FactBoxFields.Id]),
            fields[RedisKeys.FactBoxFields.Title],
            fields[RedisKeys.FactBoxFields.Content]
        );
    }
}