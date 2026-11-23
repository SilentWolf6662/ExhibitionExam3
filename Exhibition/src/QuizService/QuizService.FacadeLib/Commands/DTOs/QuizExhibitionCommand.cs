namespace QuizService.FacadeLib.Commands.DTOs
{
    // Kobling mellem en quiz og en udstilling. Bruges både til at tilføje og fjerne
    public record QuizExhibitionCommand(Guid QuizId, Guid ExhibitionId);
}
