namespace Exhibition.ContractsLib.Responses;
// IsPublished: false = kladde, kun admin ser den
public record QuizResponse(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds, bool IsPublished = true);
