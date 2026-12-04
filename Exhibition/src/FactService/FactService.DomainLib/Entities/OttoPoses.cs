using Exhibition.SharedKernelLib.Exceptions;

namespace FactService.DomainLib.Entities;

// Ottos stillinger. Samme navne som OttoPose i web-appen, som har en SVG til hver
public static class OttoPoses
{
    public static readonly IReadOnlyList<string> All = ["Standing", "Waving", "Walking"];

    public static string Validate(string? pose) =>
        All.FirstOrDefault(p => p.Equals(pose?.Trim(), StringComparison.OrdinalIgnoreCase))
        ?? throw new DomainException("Ugyldig stilling til Otto");
}
