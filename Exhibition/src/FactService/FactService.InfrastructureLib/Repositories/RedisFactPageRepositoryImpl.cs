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
public class RedisFactPageRepositoryImpl(IConnectionMultiplexer redis, IFactBoxRepository factBoxes, IMediaBoxRepository mediaBoxes) : IFactPageRepository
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

        foreach (var mediaBox in factPage.MediaBoxes)
            await mediaBoxes.CreateAsync(mediaBox);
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

        // Ældre faktasider i Redis har ikke feltet endnu
        var mediaboxIds = fields.TryGetValue(RedisKeys.FactPageFields.MediaBoxIds, out var mediaboxJson)
            ? JsonSerializer.Deserialize<List<Guid>>(mediaboxJson) ?? []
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

        // Mediebokse er deres eget aggregate, så de hentes for sig. Slettede mediebokse springes over
        var factPageMediaBoxes = new List<MediaBox>();
        foreach (var mediaboxId in mediaboxIds)
        {
            var mediabox = await mediaBoxes.GetByIdAsync(mediaboxId);
            if (mediabox is not null)
                factPageMediaBoxes.Add(mediabox);
        }

        return Restore(
            id,
            fields[RedisKeys.FactPageFields.Title],
            exhibitionIds, buttons, factPageFactBoxes, factPageMediaBoxes,
            RedisFactPageLookup.ParentId(fields),
            RedisFactPageLookup.IsPublished(fields),
            RedisFactPageLookup.Published(fields),
            RedisVersion.Read(fields));
    }

    public Task<bool> HasSubpagesAsync(Guid factPageId) =>
        RedisFactPageLookup.HasSubpagesAsync(_db, factPageId);

    // FactPage gemmes, og dens FactBoxes og MedieBoxes synkroniseres: nye oprettes, eksisterende opdateres, fjernede slettes
    public async Task UpdateAsync(FactPage factPage)
    {
        var key = RedisKeys.FactPage(factPage.Id);
        // Henter Fact- og MediaBoxes før ændringen
        var storedfactboxIds = await GetStoredFactBoxIdsAsync(factPage.Id);
        var storedmediaboxIds = await GetStoredMediaBoxIdsAsync(factPage.Id);

        // Transaktion, så hash og id i set altid opdateres sammen
        var transaction = _db.CreateTransaction();
        // Tilføjer betingelser, så opdateringen kun sker hvis FactPage ikke er ændret af andre imellem
        RedisVersion.AddConditions(transaction, key, factPage.Version);

        // Opdateringen tilføjer nye FactBoxes og MedieBoxes til FactPage, som nye objekter
        _ = transaction.HashSetAsync(key, ToHash(factPage));
        // Versionen opdateres, så andre ikke overskriver ændringen
        _ = transaction.HashSetAsync(key, RedisVersion.Field, factPage.Version + 1);

        // Udføre transaction.ExcecuteAsync, men hvis den fejler gives der en exception
        if (!await transaction.ExecuteAsync())
            throw new ConcurrencyException("FactPage er ændret eller slettet af en anden. Hent den igen og prøv igen");

        // Id'erne på de FactBoxes der ligger i FactPages nu (efter ændringen)
        // 1. Alle gemte Id'er fra FactPage gennemgås
        foreach (var factBox in factPage.FactBoxes)
        {
            // 2. Hvis Id'et ikke findes i de databasens Id'er, Gemmes den nye FactBox i databasen.
            if (!storedfactboxIds.Contains(factBox.Id))
                await factBoxes.CreateAsync(factBox);
        }

        // Id'erne på de MedieBoxes der ligger i FactPages nu (efter ændringen)
        // 1. Alle gemte Id'er fra FactPage gennemgås
        foreach (var medieBox in factPage.MediaBoxes)
        {
            // 2. Hvis Id'et ikke findes i de databasens Id'er, Gemmes den nye MedieBox i databasen.
            if (!storedmediaboxIds.Contains(medieBox.Id))
                await mediaBoxes.CreateAsync(medieBox);
        }

        // Id'erne på de FactBoxes og MedieBoxes der ligger i FactPages nu (efter ændringen)
        var currentIds = factPage.FactBoxes.Select(f => f.Id).ToList();
        currentIds.AddRange(factPage.MediaBoxes.Select(m => m.Id));

        // Slettede faktabokse og mediebokse fjernes fra Redis, men kun hvis de ikke bruges af andre FactPages
        // 1. Alle gemte Id'er (storedIds) som ikke ligger i opdateret liste (currentIds) sendes igennem looped
        foreach (var removedId in storedfactboxIds.Except(currentIds))
        {
            // 2. Id'ets object hentes
            var removed = await factBoxes.GetByIdAsync(removedId);
            // 3. Hvis objectet ikke er null, slettes objektet
            if (removed is not null)
                await factBoxes.DeleteAsync(removed);
        }
        // 1. Alle gemte Id'er (storedIds) som ikke ligger i opdateret liste (currentIds) sendes igennem looped
        foreach (var removedId in storedmediaboxIds.Except(currentIds))
        {
            // 2. Id'ets object hentes
            var removed = await mediaBoxes.GetByIdAsync(removedId);
            // 3. Hvis objectet ikke er null, slettes objektet
            if (removed is not null)
                await mediaBoxes.DeleteAsync(removed);
        }
    }

    public async Task DeleteAsync(FactPage factPage)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        // FactBoxes slettes fra denne FactPage, og slettes fra database hvis den ikke bruges af andre FactPages
        foreach (var factBox in factPage.FactBoxes)
            await factBoxes.DeleteAsync(factBox);

        foreach (var mediaBox in factPage.MediaBoxes)
            await mediaBoxes.DeleteAsync(mediaBox);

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

    // Id'erne på de MediaBoxes der ligger gemt nu (før ændringen)
    private async Task<List<Guid>> GetStoredMediaBoxIdsAsync(Guid factPageId)
    {
        var json = await _db.HashGetAsync(RedisKeys.FactPage(factPageId), RedisKeys.FactPageFields.MediaBoxIds);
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
        new HashEntry(RedisKeys.FactPageFields.MediaBoxIds, JsonSerializer.Serialize(factPage.MediaBoxes.Select(q => q.Id))),
        new HashEntry(RedisKeys.FactPageFields.ParentFactPageId, factPage.ParentFactPageId?.ToString() ?? ""),
        new HashEntry(RedisKeys.FactPageFields.IsPublished, factPage.IsPublished.ToString()),
        new HashEntry(RedisKeys.FactPageFields.Published, factPage.Published is null ? "" : JsonSerializer.Serialize(factPage.Published)),
    ];

    // Genskaber en gemt FactPage på samme måde som EF Core gør:
    // via den private constructor og private setter på Id, så domænet ikke skal ændres for Redis' skyld
    private static FactPage Restore(Guid id, string title, List<Guid> exhibitionIds, List<FactPageButtonDto> buttons,
        List<FactBox> factBoxes, List<MediaBox> mediaBoxes, Guid? parentFactPageId, bool isPublished, PublishedFactPage? published, int version)
    {
        var factPage = (FactPage)Activator.CreateInstance(typeof(FactPage), nonPublic: true)!;
        typeof(FactPage).GetProperty(nameof(FactPage.Id))!.SetValue(factPage, id);
        typeof(FactPage).GetProperty(nameof(FactPage.Version))!.SetValue(factPage, version);
        typeof(FactPage).GetProperty(nameof(FactPage.ParentFactPageId))!.SetValue(factPage, parentFactPageId);
        typeof(FactPage).GetProperty(nameof(FactPage.IsPublished))!.SetValue(factPage, isPublished);
        typeof(FactPage).GetProperty(nameof(FactPage.Published))!.SetValue(factPage, published);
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

        var mediaBoxList = (List<MediaBox>)typeof(FactPage)
            .GetField("_mediaBoxes", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(factPage)!;

        factBoxList.AddRange(factBoxes);

        mediaBoxList.AddRange(mediaBoxes);

        return factPage;
    }
}
