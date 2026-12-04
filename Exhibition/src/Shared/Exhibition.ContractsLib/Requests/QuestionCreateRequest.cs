namespace Exhibition.ContractsLib.Requests;
public record QuestionCreateRequest(string Context, IEnumerable<string> AnswerTexts, int CorrectAnswerIndex, string Explanation);
