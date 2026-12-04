namespace Exhibition.ContractsLib.Requests
{
    public record PlayerAnswerCreateRequest(Guid QuestionId, Guid AnswerOptionId);
}
