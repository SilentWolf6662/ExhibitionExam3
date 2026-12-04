namespace Exhibition.ContractsLib.Requests;
public record QuestionUpdateRequest(string Context, IEnumerable<string> AnswerTexts, int CorrectAnswerIndex, string Explanation);

