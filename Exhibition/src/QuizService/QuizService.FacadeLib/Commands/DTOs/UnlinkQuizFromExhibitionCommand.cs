namespace QuizService.FacadeLib.Commands.DTOs
{
    public record UnlinkQuizFromExhibitionCommand(Guid QuizId, Guid ExhibitionId);
}
