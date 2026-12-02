namespace Exhibition.ContractsLib.Responses;
public record QuizResponse(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds);
