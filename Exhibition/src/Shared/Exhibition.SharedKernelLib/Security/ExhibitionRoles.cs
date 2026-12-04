namespace Exhibition.SharedKernelLib.Security;

// Roller i JWT'en. Core giver rollen ved login, og alle services kræver den på admin-endpoints
public static class ExhibitionRoles
{
    public const string Administrator = "Administrator";
}
