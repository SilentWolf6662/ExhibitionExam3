using System.Text.Json;

namespace FactService.InfrastructureLib.Persistence;

/// <summary>
/// Læser det gemte JSON-indhold (skrevet af PageContent i domænet) om til DTO'er.
/// Bruges af både EF- og Redis-query handlers, så de læser på samme måde
/// </summary>
internal static class PageContentJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static IReadOnlyList<T>? Read<T>(string? json) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<List<T>>(json, Options);
}
