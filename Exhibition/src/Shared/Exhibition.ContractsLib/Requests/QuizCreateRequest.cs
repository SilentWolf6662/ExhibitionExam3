namespace Exhibition.ContractsLib.Requests;

public record QuizCreateRequest(string Title, List<QuestionCreateRequest> Questions);