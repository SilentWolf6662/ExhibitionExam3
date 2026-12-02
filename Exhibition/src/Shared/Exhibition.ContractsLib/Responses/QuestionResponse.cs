namespace Exhibition.ContractsLib.Responses;
public record QuestionResponse(Guid Id, string Context, IReadOnlyList<AnswerOptionResponse> AnswerOptions);