namespace Exhibition.Web.Services
{
    // Fejl fra et admin-kald med en besked, der kan vises direkte til administratoren
    public class AdminApiException(string message) : Exception(message);
}
