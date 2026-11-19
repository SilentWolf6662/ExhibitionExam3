using Core.ApplicationLib.Repositories;
using Core.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace Core.InfrastructureLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// Midlertidig Redis-implementering af IExhibitionRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisExhibitionRepositoryImpl(IConnectionMultiplexer redis) : IExhibitionRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(Exhibition exhibition)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Exhibition(exhibition.Id), ToHash(exhibition));
        _ = transaction.SetAddAsync(RedisKeys.ExhibitionIds, exhibition.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Udstillingen kunne ikke gemmes i Redis");
    }

    public async Task<Exhibition?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Exhibition(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Restore(
            id,
            fields[RedisKeys.ExhibitionFields.Title],
            fields.GetValueOrDefault(RedisKeys.ExhibitionFields.Description));
    }

    public async Task UpdateAsync(Exhibition exhibition) =>
        await _db.HashSetAsync(RedisKeys.Exhibition(exhibition.Id), ToHash(exhibition));

    public async Task DeleteAsync(Exhibition exhibition)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.Exhibition(exhibition.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.ExhibitionIds, exhibition.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Udstillingen kunne ikke slettes i Redis");
    }

    private static HashEntry[] ToHash(Exhibition exhibition) =>
    [
        new HashEntry(RedisKeys.ExhibitionFields.Id, exhibition.Id.ToString()),
        new HashEntry(RedisKeys.ExhibitionFields.Title, exhibition.Title),
        new HashEntry(RedisKeys.ExhibitionFields.Description, exhibition.Description),
    ];

    // Genskaber en gemt udstilling på samme måde som EF Core gør:
    // via den private constructor og private setter på Id, så domænet ikke skal ændres for Redis' skyld
    private static Exhibition Restore(Guid id, string title, string? description)
    {
        var exhibition = (Exhibition)Activator.CreateInstance(typeof(Exhibition), nonPublic: true)!;
        typeof(Exhibition).GetProperty(nameof(Exhibition.Id))!.SetValue(exhibition, id);
        exhibition.Update(title, description);

        return exhibition;
    }
}
