using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;

namespace FactService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IPageContentRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisPageContentRepositoryImpl(IConnectionMultiplexer redis) : IPageContentRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task CreateAsync(PageContent content)
    {
        var key = RedisKeys.PageContent(content.Key);

        // Kun hvis siden ikke er gemt endnu, ellers har en anden gemt den første gang imens
        var transaction = _db.CreateTransaction();
        transaction.AddCondition(Condition.KeyNotExists(key));
        WriteFields(transaction, key, content);

        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("Siden er gemt af en anden imens. Hent den igen og prøv igen");
    }

    public async Task<PageContent?> GetByKeyAsync(string key)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.PageContent(key));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());
        return Restore(key,
            fields.GetValueOrDefault(RedisKeys.PageContentFields.Json),
            fields.GetValueOrDefault(RedisKeys.PageContentFields.DraftJson),
            RedisVersion.Read(fields));
    }

    public async Task UpdateAsync(PageContent content)
    {
        var key = RedisKeys.PageContent(content.Key);

        // Gemmes kun, hvis versionen stadig er den hentede (se RedisVersion)
        var transaction = _db.CreateTransaction();
        RedisVersion.AddConditions(transaction, key, content.Version);
        WriteFields(transaction, key, content);
        _ = transaction.HashSetAsync(key, RedisVersion.Field, content.Version + 1);

        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("Siden er ændret af en anden imens. Hent den igen og prøv igen");
    }

    public Task DeleteAsync(PageContent content) =>
        _db.KeyDeleteAsync(RedisKeys.PageContent(content.Key));

    // Udgivet indhold og kladde gemmes som hver sit felt. Et felt, der er null, fjernes fra hashen
    private static void WriteFields(ITransaction transaction, RedisKey key, PageContent content)
    {
        SetOrDelete(transaction, key, RedisKeys.PageContentFields.Json, content.Json);
        SetOrDelete(transaction, key, RedisKeys.PageContentFields.DraftJson, content.DraftJson);
    }

    private static void SetOrDelete(ITransaction transaction, RedisKey key, string field, string? value)
    {
        if (value is null)
            _ = transaction.HashDeleteAsync(key, field);
        else
            _ = transaction.HashSetAsync(key, field, value);
    }

    // Genskaber det gemte indhold på samme måde som EF Core gør:
    // via den private constructor og private settere, så domænet ikke skal ændres for Redis' skyld
    private static PageContent Restore(string key, string? json, string? draftJson, int version)
    {
        var content = (PageContent)Activator.CreateInstance(typeof(PageContent), nonPublic: true)!;
        typeof(PageContent).GetProperty(nameof(PageContent.Key))!.SetValue(content, key);
        typeof(PageContent).GetProperty(nameof(PageContent.Json))!.SetValue(content, json);
        typeof(PageContent).GetProperty(nameof(PageContent.DraftJson))!.SetValue(content, draftJson);
        typeof(PageContent).GetProperty(nameof(PageContent.Version))!.SetValue(content, version);
        return content;
    }
}
