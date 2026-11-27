using FactService.ApplicationLib.Repositories;
using FactService.DomainLib.Entities;
using FactService.InfrastructureLib.Persistence.Redis;
using StackExchange.Redis;
using System.Reflection;
using System.Text.Json;

namespace FactService.InfrastructureLib.Repositories;

/// <summary>
/// Midlertidig Redis-implementering af IFactPageRepository.
/// Vælges med "Database:Provider": "Redis" i AppHost, ellers bruges EF Core-versionen.
/// </summary>
public class RedisFactPageRepositoryImpl(IConnectionMultiplexer redis) : IFactPageRepository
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

        //// Ældre faktasider i Redis har ikke feltet endnu
        //var questionIds = fields.TryGetValue(RedisKeys.FactPageFields.QuestionIds, out var questionJson)
        //    ? JsonSerializer.Deserialize<List<Guid>>(questionJson) ?? []
        //    : [];

        //// Spørgsmål er deres eget aggregate, så de hentes for sig. Slettede spørgsmål springes over
        //var quizQuestions = new List<FactBox>();
        //foreach (var questionId in questionIds)
        //{
        //    var question = await questions.GetByIdAsync(questionId);
        //    if (question is not null)
        //        quizQuestions.Add(question);
        //}

        return Restore(
            id,
            fields[RedisKeys.FactPageFields.Title],
            exhibitionIds/*, quizQuestions*/);
    }

    // FactPage gemmes, og dens FactBoxes synkroniseres: nye oprettes, eksisterende opdateres, fjernede slettes
    public async Task UpdateAsync(FactPage factPage)
    {
        //var storedIds = await GetStoredQuestionIdsAsync(factPage.Id);

        await _db.HashSetAsync(RedisKeys.FactPage(factPage.Id), ToHash(factPage));

        //foreach (var factBox in factPage.FactBoxes)
        //{
        //    if (storedIds.Contains(factBox.Id))
        //        await questions.UpdateAsync(factBox);
        //    else
        //        await questions.AddAsync(factBox);
        //}

        //var currentIds = factPage.FactBoxes.Select(q => q.Id).ToList();
        //foreach (var removedId in storedIds.Except(currentIds))
        //{
        //    var removed = await questions.GetByIdAsync(removedId);
        //    if (removed is not null)
        //        await questions.DeleteAsync(removed);
        //}
    }

    public async Task DeleteAsync(FactPage factPage)
    {
        // Transaktion, så hash og id i set altid fjernes sammen
        var transaction = _db.CreateTransaction();

        // FactBoxes hører kun til denne FactPage, så de slettes med den
        //foreach (var factBox in factPage.FactBoxes)
        //    await questions.DeleteAsync(factBox);

        _ = transaction.KeyDeleteAsync(RedisKeys.FactPage(factPage.Id));
        _ = transaction.SetRemoveAsync(RedisKeys.FactPageIds, factPage.Id.ToString());

        if (!await transaction.ExecuteAsync())
            throw new InvalidOperationException("FactPage kunne ikke slettes i Redis");
    }

    // Id'erne på de FactBoxes der ligger gemt nu (før ændringen)
    //private async Task<List<Guid>> GetStoredQuestionIdsAsync(Guid factPageId)
    //{
    //    var json = await _db.HashGetAsync(RedisKeys.FactPage(factPageId), RedisKeys.FactPageFields.FactBoxIds);
    //    return json.IsNullOrEmpty
    //        ? []
    //        : JsonSerializer.Deserialize<List<Guid>>(json.ToString()) ?? [];
    //}

    private static HashEntry[] ToHash(FactPage factPage) =>
    [
        new HashEntry(RedisKeys.FactPageFields.Id, factPage.Id.ToString()),
        new HashEntry(RedisKeys.FactPageFields.Title, factPage.Title),
        new HashEntry(RedisKeys.FactPageFields.ExhibitionIds, JsonSerializer.Serialize(factPage.ExhibitionIds)),
        //new HashEntry(RedisKeys.FactPageFields.FactBoxIds, JsonSerializer.Serialize(factPage.FactBoxes.Select(q => q.Id))),
    ];

    // Genskaber en gemt FactPage på samme måde som EF Core gør:
    // via den private constructor og private setter på Id, så domænet ikke skal ændres for Redis' skyld
    private static FactPage Restore(Guid id, string title, List<Guid> exhibitionIds/*, List<FactBox> factBoxes*/)
    {
        var factPage = (FactPage)Activator.CreateInstance(typeof(FactPage), nonPublic: true)!;
        typeof(FactPage).GetProperty(nameof(FactPage.Id))!.SetValue(factPage, id);
        factPage.Update(title);

        // Koblingerne til udstillinger lægges direkte i den private liste via den internal constructor
        var links = (List<FactPageExhibition>)typeof(FactPage)
            .GetField("_factPageExhibitions", BindingFlags.NonPublic | BindingFlags.Instance)!
            .GetValue(factPage)!;

        foreach (var exhibitionId in exhibitionIds)
            links.Add((FactPageExhibition)Activator.CreateInstance(
                typeof(FactPageExhibition), BindingFlags.NonPublic | BindingFlags.Instance, null, [exhibitionId], null)!);

        //var factBoxList = (List<FactBox>)typeof(FactPage)
        //    .GetField("_factBoxes", BindingFlags.NonPublic | BindingFlags.Instance)!
        //    .GetValue(factPage)!;

        //factBoxList.AddRange(factBoxes);

        return factPage;
    }
}
