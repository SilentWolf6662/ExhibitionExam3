using Core.ApplicationLib.Repositories;
using Core.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace Core.InfrastructureLib.Repositories;

using Core.DomainLib.Entities;

/// <summary>
/// Midlertidig Redis-implementering af IExhibitionRepository.
/// Erstattes af en EF Core-version (MariaDB/MySQL) ved kun at skifte registreringen i InfrastructureDI.
/// </summary>
public class RedisExhibitionRepositoryImpl(IConnectionMultiplexer redis) : IExhibitionRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(Exhibition exhibition)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Exhibition(exhibition.Id),
        [
            new HashEntry(RedisKeys.ExhibitionFields.Id, exhibition.Id.ToString()),
            new HashEntry(RedisKeys.ExhibitionFields.Title, exhibition.Title),
            new HashEntry(RedisKeys.ExhibitionFields.Description, exhibition.Description),
        ]);
        _ = transaction.SetAddAsync(RedisKeys.ExhibitionIds, exhibition.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Udstillingen kunne ikke gemmes i Redis");
    }
}
