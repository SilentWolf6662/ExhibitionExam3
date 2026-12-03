using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace FactService.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IMediaBoxQueries.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisMediaBoxQueryHandlerImpl(IConnectionMultiplexer redis) : IMediaBoxQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<MediaBoxDto>> GetAllAsync() =>
        (await GetAllHashesAsync())
            .Select(ToDto)
            .ToList();

    public async Task<MediaBoxDto?> GetMediaBoxByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.MediaBox(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    public async Task<IReadOnlyList<MediaBoxDto>> GetByFactPageIdAsync(Guid factPageId)
    {
        var ids = await _db.SetMembersAsync(RedisKeys.MediaBoxIds);
        if (ids.Length == 0)
            return [];

        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.MediaBox(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        // Kun mediaboxes hvor feltet FactPageId matcher
        // Bokse gemt før FactPageId kom med i hashen, findes via faktasidens liste
        var listed = await RedisFactPageLookup.BoxIdsOnPageAsync(_db, factPageId, RedisKeys.FactPageFields.MediaBoxIds);

        var factPageIdText = factPageId.ToString();
        return hashes
            .Where(h => h.Any(e => e.Name == RedisKeys.MediaBoxFields.FactPageId && e.Value == factPageIdText) ||
                        h.Any(e => e.Name == RedisKeys.MediaBoxFields.Id && Guid.TryParse(e.Value.ToString(), out var id) && listed.Contains(id)))
            .Select(ToDto)
            .ToList();
    }





    private async Task<HashEntry[][]> GetAllHashesAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.MediaBoxIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.MediaBox(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes.Where(h => h.Length > 0).ToArray();
    }

    private static MediaBoxDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new MediaBoxDto(
            Guid.Parse(fields[RedisKeys.MediaBoxFields.Id]),
            fields[RedisKeys.MediaBoxFields.Context],
            fields[RedisKeys.MediaBoxFields.MediaUrl]
        );
    }
}
