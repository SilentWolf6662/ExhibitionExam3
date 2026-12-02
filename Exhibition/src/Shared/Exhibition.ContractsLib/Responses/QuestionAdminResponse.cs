namespace Exhibition.ContractsLib.Responses;

// Spørgsmål til admin-siderne. Indeholder det rigtige svar, så det må kun sendes til en logget ind administrator
public record QuestionAdminResponse(Guid Id, string Context, Guid CorrectAnswerId, IReadOnlyList<AnswerOptionResponse> AnswerOptions);
