using Exhibition.ContractsLib.Content;

namespace Exhibition.Web.ServiceInterfaces
{
    // Indholdet på de faste sider (FactService). Sidernes layout ligger i web-appen, kun indholdet kan rettes i admin
    public interface IPageContentService
    {
        // Til gæsterne: det udgivne indhold, ellers standard-indholdet (også hvis API'et ikke svarer)
        Task<IReadOnlyList<WasteStep>> GetWasteHierarchyAsync();
        Task<IReadOnlyList<MaterialJourney>> GetMaterialJourneysAsync();

        // Til admin: det udgivne indhold. null = intet udgivet, så skærmene viser standard-indholdet
        Task<IReadOnlyList<WasteStepContent>?> GetPublishedWasteHierarchyAsync();
        Task<IReadOnlyList<MaterialJourneyContent>?> GetPublishedMaterialJourneysAsync();
    }
}
