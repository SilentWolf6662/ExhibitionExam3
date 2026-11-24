namespace QuizService.FacadeLib.Commands.DTOs
{
    public record LinkQuizToExhibitionCommand(Guid QuizId, Guid ExhibitionId);
}
