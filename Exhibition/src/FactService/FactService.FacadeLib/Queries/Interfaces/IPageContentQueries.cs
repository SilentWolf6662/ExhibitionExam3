using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Queries.Interfaces
{
    // Indholdet på de faste sider.
    // draft = false: det udgivne indhold. null = intet udgivet, så web-appen viser sit standard-indhold.
    // draft = true: kladden (kun til admin). null = ingen kladde
    public interface IPageContentQueries
    {
        Task<IReadOnlyList<WasteStepDto>?> GetWasteHierarchyAsync(bool draft = false);

        Task<IReadOnlyList<MaterialJourneyDto>?> GetMaterialJourneysAsync(bool draft = false);
    }
}
