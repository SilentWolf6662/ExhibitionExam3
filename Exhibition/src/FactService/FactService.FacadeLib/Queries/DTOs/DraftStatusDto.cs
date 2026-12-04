namespace FactService.FacadeLib.Queries.DTOs;

// IsPublished: gæsterne kan se faktasiden. HasUnpublishedChanges: admin har rettet siden sidste udgivelse
public record DraftStatusDto(bool IsPublished, bool HasUnpublishedChanges);
