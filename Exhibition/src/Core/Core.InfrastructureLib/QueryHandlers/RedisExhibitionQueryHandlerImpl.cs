using Core.FacadeLib.Queries.DTOs;
using Core.FacadeLib.Queries.Interfaces;
using Core.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace Core.InfrastructureLib.QueryHandlers;

/// <summary>
/// Midlertidig Redis-implementering af IExhibitionQueries.
/// Erstattes af en EF Core-version (MariaDB/MySQL) ved kun at skifte registreringen i InfrastructureDI.
/// </summary>
public class RedisExhibitionQueryHandlerImpl(IConnectionMultiplexer redis) : IExhibitionQueries
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task<IReadOnlyList<ExhibitionDto>> GetAllAsync()
    {
        var ids = await _db.SetMembersAsync(RedisKeys.ExhibitionIds);
        if (ids.Length == 0)
            return [];

        // Henter alle hashes i én omgang (pipelining) i stedet for én request ad gangen
        var tasks = ids
            .Select(id => _db.HashGetAllAsync(RedisKeys.Exhibition(Guid.Parse(id.ToString()))))
            .ToArray();
        var hashes = await Task.WhenAll(tasks);

        return hashes
            .Where(h => h.Length > 0)
            .Select(ToDto)
            .ToList();
    }

    public async Task<ExhibitionDto?> GetExhibitionByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Exhibition(id));

        return hash.Length == 0 ? null : ToDto(hash);
    }

    private static ExhibitionDto ToDto(HashEntry[] hash)
    {
        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return new ExhibitionDto(
            Guid.Parse(fields[RedisKeys.ExhibitionFields.Id]),
            fields[RedisKeys.ExhibitionFields.Title],
            fields.GetValueOrDefault(RedisKeys.ExhibitionFields.Description));
    }
}
