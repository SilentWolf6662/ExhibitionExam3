namespace Exhibition.ContractsLib.Responses;

public record FactPageResponse(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds);