namespace QuizService.FacadeLib.Queries.DTOs
{
    public record AnswerOptionDto(Guid Id, Guid QuestionId, string Context);
}
