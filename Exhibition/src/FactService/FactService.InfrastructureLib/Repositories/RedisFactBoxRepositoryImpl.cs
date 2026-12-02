using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace FactService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IFactBoxRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisFactBoxRepositoryImpl(IConnectionMultiplexer redis) : IFactBoxRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task CreateAsync(FactBox factBox)
    {
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.FactBox(factBox.Id), ToHash(factBox));
        _ = transaction.SetAddAsync(RedisKeys.FactBoxIds, factBox.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("FactBox kunne ikke gemmes i Redis");
    }

    public async Task<FactBox?> GetByIdAsync(Guid Id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.FactBox(Id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        // Faktabokse gemt før FactPageId kom med i hashen har ikke feltet
        var factPageId = fields.TryGetValue(RedisKeys.FactBoxFields.FactPageId, out var pageIdText)
            ? Guid.Parse(pageIdText)
            : Guid.Empty;

        // Gammel boks uden feltet: faktasiden findes via dens liste, og feltet gemmes, så det kun sker én gang
        if (factPageId == Guid.Empty)
        {
            factPageId = await RedisFactPageLookup.FindOwnerPageAsync(_db, Id, RedisKeys.FactPageFields.FactBoxIds);
            if (factPageId != Guid.Empty)
                await _db.HashSetAsync(RedisKeys.FactBox(Id), RedisKeys.FactBoxFields.FactPageId, factPageId.ToString());
        }

        return Restore(
            Id,
            factPageId,
            fields[RedisKeys.FactBoxFields.Title],
            fields[RedisKeys.FactBoxFields.Content]);
    }

    public async Task UpdateAsync(FactBox factBox)
    {
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.FactBox(factBox.Id), ToHash(factBox));

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("FactBox kunne ikke opdateres i Redis");
    }

    public async Task DeleteAsync(FactBox factBox)
    {
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.FactBox(factBox.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.FactBoxIds, factBox.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("FactBox kunne ikke slettes i Redis");
    }





    private static HashEntry[] ToHash(FactBox factBox) =>
    [
        new HashEntry(RedisKeys.FactBoxFields.Id, factBox.Id.ToString()),
        // Bruges til at finde faktasidens bokse og faktasiden ved sletning
        new HashEntry(RedisKeys.FactBoxFields.FactPageId, factBox.FactPageId.ToString()),
        new HashEntry(RedisKeys.FactBoxFields.Title, factBox.Title ?? string.Empty),
        new HashEntry(RedisKeys.FactBoxFields.Content, factBox.Content ?? string.Empty),
    ];


    // Genskaber en gemt factBox på samme måde som EF Core gør: via private constructors og private setters.
    // FactBox.Update kan ikke bruges her, da den laver nye svarmuligheder med nye Id'er,
    // så CorrectAnswerId ikke længere ville passe
    private static FactBox Restore(Guid id, Guid factPageId, string title, string content)
    {
        var factBox = (FactBox)Activator.CreateInstance(typeof(FactBox), nonPublic: true)!;
        typeof(FactBox).GetProperty(nameof(FactBox.Id))!.SetValue(factBox, id);
        typeof(FactBox).GetProperty(nameof(FactBox.FactPageId))!.SetValue(factBox, factPageId);
        factBox.Update(title, content);

        return factBox;
    }
}