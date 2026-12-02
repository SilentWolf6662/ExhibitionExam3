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
    }
}
