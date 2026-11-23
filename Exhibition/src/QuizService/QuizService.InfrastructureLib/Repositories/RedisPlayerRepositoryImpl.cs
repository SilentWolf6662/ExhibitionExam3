using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IPlayerRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisPlayerRepositoryImpl(IConnectionMultiplexer redis) : IPlayerRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(Player player)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.Player(player.Id), ToHash(player));
        _ = transaction.SetAddAsync(RedisKeys.PlayerIds, player.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Spilleren kunne ikke gemmes i Redis");
    }

    public async Task<Player?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Player(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Restore(
            id,
            Guid.Parse(fields[RedisKeys.PlayerFields.QuizId]));
    }

    public async Task DeleteAsync(Player player)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.KeyDeleteAsync(RedisKeys.Player(player.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.PlayerIds, player.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Spilleren kunne ikke slettes i Redis");
    }

    private static HashEntry[] ToHash(Player player) =>
    [
        new HashEntry(RedisKeys.PlayerFields.Id, player.Id.ToString()),
        new HashEntry(RedisKeys.PlayerFields.QuizId, player.QuizId.ToString())
    ];

    // Genskaber et gemt Spiller på samme måde som EF Core gør: via private constructors og private setters.
    private static Player Restore(Guid id, Guid quizId)
    {
        var player = (Player)Activator.CreateInstance(typeof(Player), nonPublic: true)!;
        SetProperty(player, nameof(Player.Id), id);
        SetProperty(player, nameof(Player.QuizId), quizId);

        return player;
    }

    private static void SetProperty(object target, string name, object value) =>
        target.GetType().GetProperty(name)!.SetValue(target, value);
}
