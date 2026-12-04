namespace QuizService.FacadeLib.Commands.DTOs
{
    public record PlayerAnswerCreateCommand(Guid PlayerId, Guid QuestionId, Guid AnswerOptionId);
}
