namespace Exhibition.ContractsLib.Responses;

// Svaret på et spillersvar: om det var rigtigt, og Ottos korte forklaring. Det rigtige svar sendes ikke
public record AnswerResultResponse(bool IsCorrect, string Explanation);
