using Microsoft.EntityFrameworkCore;
using QuizService.DomainLib.Entities;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence;

namespace QuizService.InfrastructureLib.QueryHandlers;

/// <summary>
/// EF Core-implementering af IQuizQueries (MySQL/MariaDB).
/// Læser kun, så AsNoTracking og projektion direkte til DTO (henter kun de kolonner der skal bruges).
/// </summary>
public class EfQuizQueryHandlerImpl(QuizServiceDbContext db) : IQuizQueries
{
    public async Task<IReadOnlyList<QuizDto>> GetAllAsync() =>
        await db.Quizzes
            .AsNoTracking()
            .Select(q => new QuizDto(q.Id, q.Title, q.QuizExhibitions.Select(e => e.ExhibitionId).ToList(), q.IsPublished, TitleOf(q.Published)))
            .ToListAsync();

    public async Task<QuizDto?> GetQuizByIdAsync(Guid id) =>
        await db.Quizzes
            .AsNoTracking()
            .Where(q => q.Id == id)
            .Select(q => new QuizDto(q.Id, q.Title, q.QuizExhibitions.Select(e => e.ExhibitionId).ToList(), q.IsPublished, TitleOf(q.Published)))
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<QuizDto>> GetQuizzesByExhibitionIdAsync(Guid id) =>
        await db.Quizzes
            .AsNoTracking()
            .Where(q => q.QuizExhibitions.Any(e => e.ExhibitionId == id))
            .Select(q => new QuizDto(q.Id, q.Title, q.QuizExhibitions.Select(e => e.ExhibitionId).ToList(), q.IsPublished, TitleOf(q.Published)))
            .ToListAsync();

    // Kaldes efter data er hentet (sidste Select), da EF ikke kan slå op i JSON-kolonnen
    private static string? TitleOf(PublishedQuiz? published) => published?.Title;
}
