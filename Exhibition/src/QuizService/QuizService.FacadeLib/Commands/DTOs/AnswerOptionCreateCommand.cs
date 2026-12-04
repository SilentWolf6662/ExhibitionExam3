namespace QuizService.FacadeLib.Commands.DTOs
{
    public record AnswerOptionCreateCommand(Guid QuestionId, string Context);
}
