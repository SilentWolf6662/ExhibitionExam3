using System.Text.Json;
using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

/// <summary>
/// Indholdet på en af de faste sider (Affaldshierarki og "Hvad sker der med...?").
/// Sidernes layout ligger fast i web-appen, kun indholdet (tekster, ikoner, farver, Ottos replikker) gemmes her.
/// Indholdet gemmes samlet som JSON, fordi siden altid hentes og gemmes som én helhed.
/// Json er det udgivne indhold, som skærmene viser. DraftJson er en kladde, som kun admin ser, indtil den udgives.
/// Er intet udgivet, viser web-appen sit indbyggede standard-indhold
/// </summary>
public class PageContent
{
    // Nøglerne er de faste siders URL-del, så det er let at se, hvilken side indholdet hører til
    public const string WasteHierarchyKey = "affaldshierarki";
    public const string MaterialJourneysKey = "hvad-sker-der-med";

    public static readonly IReadOnlyList<string> Keys = [WasteHierarchyKey, MaterialJourneysKey];

    // Affaldshierarkiet har altid fem trin, så trappen på siden ser ens ud
    public const int WasteStepCount = 5;
    public const int MaxJourneys = 20;

    public string Key { get; private set; } = string.Empty;

    // Stiger med 1 hver gang den gemmes. Repository bruger den til optimistisk concurrency
    public int Version { get; private set; }

    // Det udgivne indhold, som skærmene viser. null = intet udgivet, så skærmene viser standard-indholdet
    public string? Json { get; private set; }

    // Kladde, som kun admin ser. null = ingen kladde
    public string? DraftJson { get; private set; }

    public bool HasDraft => DraftJson is not null;

    // Hverken udgivet indhold eller kladde, så der er intet at gemme
    public bool IsEmpty => Json is null && DraftJson is null;

    private PageContent() { } // Til EF Core

    private PageContent(string key)
    {
        if (!Keys.Contains(key))
            throw new DomainException("Siden findes ikke");

        Key = key;
    }

    public static PageContent Create(string key) => new(key);

    // Alle fem trin gemmes på én gang, bedste løsning først.
    // asDraft = true: gemmes som kladde, skærmene viser stadig det udgivne
    public void SetWasteHierarchy(IReadOnlyList<WasteStep> steps, bool asDraft = false)
    {
        EnsureKey(WasteHierarchyKey);

        if (steps is null || steps.Count != WasteStepCount)
            throw new DomainException($"Affaldshierarkiet skal have præcis {WasteStepCount} trin");

        Save(JsonSerializer.Serialize(steps), asDraft);
    }

    // Alle historierne gemmes på én gang, i den rækkefølge de vises.
    // asDraft = true: gemmes som kladde, skærmene viser stadig det udgivne
    public void SetMaterialJourneys(IReadOnlyList<MaterialJourney> journeys, bool asDraft = false)
    {
        EnsureKey(MaterialJourneysKey);

        if (journeys is null || journeys.Count == 0)
            throw new DomainException("Der skal være mindst én ting at fortælle om");

        if (journeys.Count > MaxJourneys)
            throw new DomainException($"Der kan højst være {MaxJourneys} ting");

        if (journeys.Select(j => j.Name.ToLowerInvariant()).Distinct().Count() != journeys.Count)
            throw new DomainException("To ting må ikke have samme navn");

        Save(JsonSerializer.Serialize(journeys), asDraft);
    }

    // Kladden smides væk. Det udgivne indhold er uændret
    public void DiscardDraft()
    {
        if (!HasDraft)
            throw new DomainException("Siden har ingen kladde");

        DraftJson = null;
    }

    // Udgivelse erstatter det udgivne indhold, og kladden er så brugt op
    private void Save(string json, bool asDraft)
    {
        if (asDraft)
        {
            DraftJson = json;
            return;
        }

        Json = json;
        DraftJson = null;
    }

    private void EnsureKey(string expected)
    {
        if (Key != expected)
            throw new DomainException("Indholdet passer ikke til siden");
    }
}
