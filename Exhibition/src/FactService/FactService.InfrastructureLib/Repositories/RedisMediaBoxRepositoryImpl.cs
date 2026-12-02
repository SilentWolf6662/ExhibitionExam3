using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace FactService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IMediaBoxRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisMediaBoxRepositoryImpl(IConnectionMultiplexer redis) : IMediaBoxRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task CreateAsync(MediaBox mediaBox)
    {
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.MediaBox(mediaBox.Id), ToHash(mediaBox));
        _ = transaction.SetAddAsync(RedisKeys.MediaBoxIds, mediaBox.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("MediaBox kunne ikke gemmes i Redis");
    }

    public async Task<MediaBox?> GetByIdAsync(Guid Id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.MediaBox(Id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        // Mediebokse gemt før FactPageId kom med i hashen har ikke feltet
        var factPageId = fields.TryGetValue(RedisKeys.MediaBoxFields.FactPageId, out var pageIdText)
            ? Guid.Parse(pageIdText)
            : Guid.Empty;

        // Gammel boks uden feltet: faktasiden findes via dens liste, og feltet gemmes, så det kun sker én gang
        if (factPageId == Guid.Empty)
        {
            factPageId = await RedisFactPageLookup.FindOwnerPageAsync(_db, Id, RedisKeys.FactPageFields.MediaBoxIds);
            if (factPageId != Guid.Empty)
                await _db.HashSetAsync(RedisKeys.MediaBox(Id), RedisKeys.MediaBoxFields.FactPageId, factPageId.ToString());
        }

        return Restore(
            Id,
            factPageId,
            fields[RedisKeys.MediaBoxFields.Context],
            fields[RedisKeys.MediaBoxFields.MediaUrl]);
    }

    public async Task UpdateAsync(MediaBox mediaBox)
    {
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.MediaBox(mediaBox.Id), ToHash(mediaBox));

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("MediaBox kunne ikke opdateres i Redis");
    }

    public async Task DeleteAsync(MediaBox mediaBox)
    {
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.MediaBox(mediaBox.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.MediaBoxIds, mediaBox.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("MediaBox kunne ikke slettes i Redis");
    }





    private static HashEntry[] ToHash(MediaBox mediaBox) =>
    [
        new HashEntry(RedisKeys.MediaBoxFields.Id, mediaBox.Id.ToString()),
        // Bruges til at finde faktasidens mediebokse og faktasiden ved sletning
        new HashEntry(RedisKeys.MediaBoxFields.FactPageId, mediaBox.FactPageId.ToString()),
        new HashEntry(RedisKeys.MediaBoxFields.Context, mediaBox.Context ?? string.Empty),
        new HashEntry(RedisKeys.MediaBoxFields.MediaUrl, mediaBox.MediaUrl ?? string.Empty),
    ];


    // Genskaber en gemt mediaBox på samme måde som EF Core gør: via private constructors og private setters.
    // MediaBox.Update kan ikke bruges her, da den laver nye svarmuligheder med nye Id'er,
    // så CorrectAnswerId ikke længere ville passe
    private static MediaBox Restore(Guid id, Guid factPageId, string title, string content)
    {
        var mediaBox = (MediaBox)Activator.CreateInstance(typeof(MediaBox), nonPublic: true)!;
        typeof(MediaBox).GetProperty(nameof(MediaBox.Id))!.SetValue(mediaBox, id);
        typeof(MediaBox).GetProperty(nameof(MediaBox.FactPageId))!.SetValue(mediaBox, factPageId);
        mediaBox.Update(title, content);

        return mediaBox;
    }
}