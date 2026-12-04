namespace QuizService.FacadeLib.Queries.DTOs
{
    // IsPublished: false = kladde, kun admin ser den. PublishedTitle: titlen i den udgivne udgave (null = som Title)
    public record QuizDto(Guid Id, string Title, IReadOnlyList<Guid> ExhibitionIds, bool IsPublished = true, string? PublishedTitle = null);
}
