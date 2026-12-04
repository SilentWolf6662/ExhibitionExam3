namespace Exhibition.ContractsLib.Responses;

// IsPublished: gæsterne kan se den. HasUnpublishedChanges: admin har rettet siden sidste udgivelse
public record DraftStatusResponse(bool IsPublished, bool HasUnpublishedChanges);
