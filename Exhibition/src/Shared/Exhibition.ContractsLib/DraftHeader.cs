namespace Exhibition.ContractsLib;

/// <summary>
/// Headeren web-appen sender, når admin vil se kladden i stedet for den udgivne udgave
/// (admin-siderne og "Se som gæst"). API'erne viser kun kladden, hvis afsenderen også er logget ind som administrator
/// </summary>
public static class DraftHeader
{
    public const string Name = "X-Show-Draft";
    public const string Value = "true";
}
