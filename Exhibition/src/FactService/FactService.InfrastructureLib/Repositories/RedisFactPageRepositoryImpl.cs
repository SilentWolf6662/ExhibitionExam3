using Exhibition.SharedKernelLib.Exceptions;
using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.FacadeLib.Queries.DTOs;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Reflection;
using System.Text.Json;

namespace FactService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IFactPageRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisFactPageRepositoryImpl(IConnectionMultiplexer redis, IFactBoxRepository factBoxes) : IFactPageRepository
{
    private readonly IDatabase _db = redis.GetDatabase();

    public async Task CreateAsync(FactPage factPage)
    {
        // Transaktion, så hash og id-set altid gemmes sammen
        var transaction = _db.CreateTransaction();

        _ = transaction.HashSetAsync(RedisKeys.FactPage(factPage.Id), ToHash(factPage));
        _ = transaction.SetAddAsync(RedisKeys.FactPageIds, factPage.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("FactPage kunne ikke gemmes i Redis");

        foreach (var factBox in factPage.FactBoxes)
            await factBoxes.CreateAsync(factBox);
    }

    public async Task<FactPage?> GetByIdAsync(Guid id)
    {
        var hash = await _db.HashGetAllAsync(RedisKeys.FactPage(id));
        if (hash.Length == 0)
            return null;

        var fields = hash.ToDictionary(e => e.Name.ToString(), e => e.Value.ToString());

        // Ældre faktasider i Redis har ikke feltet endnu
        var exhibitionIds = fields.TryGetValue(RedisKeys.FactPageFields.ExhibitionIds, out var json)
            ? JsonSerializer.Deserialize<List<Guid>>(json) ?? []
            : [];

        // Ældre faktasider i Redis har ikke feltet endnu
        var factboxIds = fields.TryGetValue(RedisKeys.FactPageFields.FactBoxIds, out var factboxJson)
            ? JsonSerializer.Deserialize<List<Guid>>(factboxJson) ?? []
            : [];

        // Faktabokse er deres eget aggregate, så de hentes for sig. Slettede faktabokse springes over
        var factPageFactBoxes = new List<FactBox>();
        foreach (var factboxId in factboxIds)
        {
            var factbox = await factBoxes.GetByIdAsync(factboxId);
            if (factbox is not null)
                factPageFactBoxes.Add(factbox);
        }

        // Fakta-knapperne på startsiderne. Ældre faktasider i Redis har ikke feltet endnu
        var buttons = fields.TryGetValue(RedisKeys.FactPageFields.ExhibitionButtons, out var buttonsJson)
            ? JsonSerializer.Deserialize<List<FactPageButtonDto>>(buttonsJson) ?? []
            : [];

        return Restore(
            id,
            fields[RedisKeys.FactPageFields.Title],
            exhibitionIds, buttons, factPageFactBoxes,
            RedisVersion.Read(fields));
    }

    // FactPage gemmes, og dens FactBoxes synkroniseres: nye oprettes, eksisterende opdateres, fjernede slettes
    public async Task UpdateAsync(FactPage factPage)
    {
        var key = RedisKeys.FactPage(factPage.Id);
        var storedIds = await GetStoredFactBoxIdsAsync(factPage.Id);

        var transaction = _db.CreateTransaction();
        RedisVersion.AddConditions(transaction, key, factPage.Version);

        _ = transaction.HashSetAsync(key, ToHash(factPage));
        _ = transaction.HashSetAsync(key, RedisVersion.Field, factPage.Version + 1);

        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("FactPage er ændret eller slettet af en anden. Hent den igen og prøv igen");

        // Id'erne på de FactBoxes der ligger i FactPages nu (efter ændringen)
        foreach (var factBox in factPage.FactBoxes)
        {
            if (!storedIds.Contains(factBox.Id))
                await factBoxes.CreateAsync(factBox);
        }

        // Id'erne på de FactBoxes der ligger i FactPages nu (efter ændringen)
        var currentIds = factPage.FactBoxes.Select(f => f.Id).ToList();

        // Slettede faktabokse fjernes fra Redis, men kun hvis de ikke bruges af andre FactPages
        foreach (var removedId in storedIds.Except(currentIds))
        {
            var removed = await factBoxes.GetByIdAsync(removedId);
            if (removed is not null)
                await factBoxes.DeleteAsync(removed);
        }
    }

    public async Task DeleteAsync(FactPage factPage)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        // FactBoxes hører kun til denne FactPage, så de slettes med den
        foreach (var factBox in factPage.FactBoxes)
            await factBoxes.DeleteAsync(factBox);

        _ = transaction.KeyDeleteAsync(RedisKeys.FactPage(factPage.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.FactPageIds, factPage.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("FactPage kunne ikke slettes i Redis");
    }

    // Id'erne på de FactBoxes der ligger gemt nu (før ændringen)
    private async Task<List<Guid>> GetStoredFactBoxIdsAsync(Guid factPageId)
    {
        var json = await _db.HashGetAsync(RedisKeys.FactPage(factPageId), RedisKeys.FactPageFields.FactBoxIds);
        return json.IsNullOrEmpty
            ? []
            : JsonSerializer.Deserialize<List<Guid>>(json.ToString()) ?? [];
    }

    private static HashEntry[] ToHash(FactPage factPage) =>
    [
        new HashEntry(RedisKeys.FactPageFields.Id, factPage.Id.ToString()),
        new HashEntry(RedisKeys.FactPageFields.Title, factPage.Title),
        new HashEntry(RedisKeys.FactPageFields.ExhibitionIds, JsonSerializer.Serialize(factPage.ExhibitionIds)),
        new HashEntry(RedisKeys.FactPageFields.ExhibitionButtons, JsonSerializer.Serialize(
            factPage.FactPageExhibitions
                .Where(e => e.ButtonSlot != null)
                .Select(e => new FactPageButtonDto(e.ExhibitionId, e.ButtonSlot!.Value, e.ButtonText!)))),
        new HashEntry(RedisKeys.FactPageFields.FactBoxIds, JsonSerializer.Serialize(factPage.FactBoxes.Select(q => q.Id))),
    ];

    // Genskaber en gemt FactPage på samme måde som EF Core gør:
    // via den private constructor og private setter på Id, så domænet ikke skal ændres for Redis' skyld
    private static FactPage Restore(Guid id, string title, List<Guid> exhibitionIds, List<FactPageButtonDto> buttons, List<FactBox> factBoxes, int version)
    {
        var factPage = (FactPage)Activator.CreateInstance(typeof(FactPage), nonPublic: true)!;
        typeof(FactPage).GetProperty(nameof(FactPage.Id))!.SetValue(factPage, id);
        typeof(FactPage).GetProperty(nameof(FactPage.Version))!.SetValue(factPage, version);
        factPage.Update(title);

        // Koblingerne til udstillinger lægges direkte i den private liste via den internal constructor
        var links = (List<FactPageExhibition>)typeof(FactPage)
            .GetField("_factPageExhibitions", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(factPage)!;

        foreach (var exhibitionId in exhibitionIds)
            links.Add((FactPageExhibition)Activator.CreateInstance(
                typeof(FactPageExhibition), BindingFlags.NonPublic | BindingFlags.Instance, null, [exhibitionId], null)!);

        // Knappen lægges på koblingen via den internal SetButton, som domænet selv bruger
        var setButton = typeof(FactPageExhibition).GetMethod("SetButton", BindingFlags.NonPublic | BindingFlags.Instance)!;
        foreach (var button in buttons)
        {
            var link = links.FirstOrDefault(l => l.ExhibitionId == button.ExhibitionId);
            if (link is not null)
                setButton.Invoke(link, [button.Slot, button.Text]);
        }

        var factBoxList = (List<FactBox>)typeof(FactPage)
            .GetField("_factBoxes", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(factPage)!;

        factBoxList.AddRange(factBoxes);

        return factPage;
    }
}
