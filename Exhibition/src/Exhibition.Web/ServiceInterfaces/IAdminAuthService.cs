namespace Exhibition.Web.ServiceInterfaces
{
    public interface IAdminAuthService
    {
        // Logger ind og gemmer tokenet i AdminSession. false ved forkert brugernavn eller adgangskode
        Task<bool> LoginAsync(string username, string password);

        // Logger ud (fjerner også API'ets cookie)
        Task LogoutAsync();

        // Opretter en ny administrator og returnerer id'et
        Task<Guid> CreateAdministratorAsync(string username, string password);

        // Alle administratorer (id og brugernavn)
        Task<IReadOnlyList<Exhibition.ContractsLib.Responses.AdministratorResponse>> GetAdministratorsAsync();

        // Ny adgangskode til en administrator (sig selv eller en kollega)
        Task ChangePasswordAsync(Guid administratorId, string password);

        // Sletter en administrator. API'et afviser at slette sig selv og den sidste
        Task DeleteAdministratorAsync(Guid administratorId);
    }
}
