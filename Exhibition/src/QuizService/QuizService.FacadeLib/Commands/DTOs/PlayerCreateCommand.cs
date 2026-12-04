namespace QuizService.FacadeLib.Commands.DTOs
{
    // IsPreview: forhåndsvisning fra admin-siden, så resultatet ikke kommer på highscoren
    public record PlayerCreateCommand(Guid QuizId, bool IsPreview = false);
}
