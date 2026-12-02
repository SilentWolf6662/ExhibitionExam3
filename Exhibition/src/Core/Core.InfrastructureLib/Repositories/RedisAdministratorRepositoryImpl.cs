using Core.ApplicationLib.Repositories;
using Core.DomainLib.Entities;
using Core.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace Core.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IAdministratorRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisAdministratorRepositoryImpl(IConnectionMultiplexer redis) : IAdministratorRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task AddAsync(Administrator administrator)
    {
        // Transaktion, så admin-hash og brugernavn-opslag altid gemmes sammen.
        // Betingelsen afviser hele transaktionen, hvis brugernavnet blev taget imens
        var transaction = _db.CreateTransaction();
        transaction.AddCondition(Condition.HashNotExists(RedisKeys.AdministratorUsernames, administrator.Username));

        _ = transaction.HashSetAsync(RedisKeys.Administrator(administrator.Id), ToHash(administrator));
        _ = transaction.HashSetAsync(RedisKeys.AdministratorUsernames, administrator.Username, administrator.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Administratoren kunne ikke gemmes i Redis (brugernavnet er måske taget)");
    }

    public async Task<Administrator?> GetByUsernameAsync(string username)
    {
        var id = await _db.HashGetAsync(RedisKeys.AdministratorUsernames, username);
        if (id.IsNullOrEmpty)
            return null;

        return await GetByIdAsync(Guid.Parse(id.ToString()));
    }

    // Brugernavn-opslaget (brugernavn -> id) indeholder alle administratorer
    public async Task<IReadOnlyList<Administrator>> GetAllAsync()
    {
        var entries = await _db.HashGetAllAsync(RedisKeys.AdministratorUsernames);
        var administrators = new List<Administrator>();

        foreach (var entry in entries)
        {
            var administrator = await GetByIdAsync(Guid.Parse(entry.Value.ToString()));
            if (administrator is not null)
                administrators.Add(administrator);
        }

        return administrators.OrderBy(a => a.Username).ToList();
    }

    public async Task UpdateAsync(Administrator administrator) =>
        await _db.HashSetAsync(RedisKeys.Administrator(administrator.Id), ToHash(administrator));

    public async Task DeleteAsync(Administrator administrator)
    {
        // Transaktion, så admin-hash og brugernavn-opslag altid fjernes sammen
        var transaction = _db.CreateTransaction();
        _ = transaction.KeyDeleteAsync(RedisKeys.Administrator(administrator.Id));
        _ = transaction.HashDeleteAsync(RedisKeys.AdministratorUsernames, administrator.Username);

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("Administratoren kunne ikke slettes i Redis");
    }

    public async Task<Administrator?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.Administrator(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        return Restore(
            Guid.Parse(fields[RedisKeys.AdministratorFields.Id]),
            fields[RedisKeys.AdministratorFields.Username],
            fields[RedisKeys.AdministratorFields.PasswordHash]);
    }

    private static HashEntry[] ToHash(Administrator administrator) =>
    [
        new HashEntry(RedisKeys.AdministratorFields.Id, administrator.Id.ToString()),
        new HashEntry(RedisKeys.AdministratorFields.Username, administrator.Username),
        new HashEntry(RedisKeys.AdministratorFields.PasswordHash, administrator.PasswordHash),
    ];

    // Genskaber en gemt admin på samme måde som EF Core gør: via den private constructor og private setters
    private static Administrator Restore(Guid id, string username, string passwordHash)
    {
        var administrator = (Administrator)Activator.CreateInstance(typeof(Administrator), nonPublic: true)!;
        SetProperty(administrator, nameof(Administrator.Id), id);
        SetProperty(administrator, nameof(Administrator.Username), username);
        SetProperty(administrator, nameof(Administrator.PasswordHash), passwordHash);

        return administrator;
    }

    private static void SetProperty(object target, string name, object value) =>
        target.GetType().GetProperty(name)!.SetValue(target, value);
}
