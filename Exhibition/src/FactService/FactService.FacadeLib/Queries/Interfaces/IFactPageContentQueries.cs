using FactService.FacadeLib.Queries.DTOs;

namespace FactService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Læsninger der skal kende forskel på kladden og den udgivne udgave af en faktaside
/// </summary>
public interface IFactPageContentQueries
{
    // Boksene i den udgave gæsterne ser. null hvis faktasiden ikke findes eller ikke er udgivet
    Task<IReadOnlyList<FactBoxDto>?> GetPublishedFactBoxesAsync(Guid factPageId);
    Task<IReadOnlyList<MediaBoxDto>?> GetPublishedMediaBoxesAsync(Guid factPageId);

    // null hvis faktasiden ikke findes
    Task<DraftStatusDto?> GetDraftStatusAsync(Guid factPageId);
}
