using FactService.ApplicationLib.Repositories;
using FactService.FacadeLib.Queries.DTOs;
using FactService.FacadeLib.Queries.Interfaces;

namespace FactService.ApplicationLib.Queries;

/// <summary>
/// Henter hele faktasiden via repository, fordi domænet afgør hvad der er udgivet, og om der er ændringer siden
/// </summary>
public class FactPageContentQueries(IFactPageRepository repository) : IFactPageContentQueries
{
    public async Task<IReadOnlyList<FactBoxDto>?> GetPublishedFactBoxesAsync(Guid factPageId)
    {
        var content = (await repository.GetByIdAsync(factPageId))?.ContentForGuests;
        return content?.FactBoxes.Select(b => new FactBoxDto(b.Id, b.Title!, b.Content!)).ToList();
    }

    public async Task<IReadOnlyList<MediaBoxDto>?> GetPublishedMediaBoxesAsync(Guid factPageId)
    {
        var content = (await repository.GetByIdAsync(factPageId))?.ContentForGuests;
        return content?.MediaBoxes.Select(b => new MediaBoxDto(b.Id, b.Context!, b.MediaUrl!)).ToList();
    }

    public async Task<DraftStatusDto?> GetDraftStatusAsync(Guid factPageId)
    {
        var factPage = await repository.GetByIdAsync(factPageId);
        return factPage is null ? null : new DraftStatusDto(factPage.IsPublished, factPage.HasUnpublishedChanges);
    }
}
