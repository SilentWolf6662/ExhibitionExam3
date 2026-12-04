using Microsoft.EntityFrameworkCore;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence;

namespace QuizService.InfrastructureLib.QueryHandlers;

/// <summary>
/// EF Core-implementering af IQuestionQueries (MySQL/MariaDB).
/// Læser kun, så AsNoTracking og projektion direkte til DTO (henter kun de kolonner der skal bruges).
/// </summary>
public class EfQuestionQueryHandlerImpl(QuizServiceDbContext db) : IQuestionQueries
{
    public async Task<IReadOnlyList<QuestionDto>> GetAllAsync() =>
        await db.Questions
            .AsNoTracking()
            .Select(q => new QuestionDto(q.Id, q.Context, q.Explanation, q.CorrectAnswerId,
                q.AnswerOptions
                    .OrderBy(a => a.SortOrder)
                    .Select(a => new AnswerOptionDto(a.Id, a.QuestionId, a.Context))
                    .ToList()))
            .ToListAsync();

    public async Task<QuestionDto?> GetQuestionByIdAsync(Guid id) =>
        await db.Questions
            .AsNoTracking()
            .Where(q => q.Id == id)
            .Select(q => new QuestionDto(q.Id, q.Context, q.Explanation, q.CorrectAnswerId,
                q.AnswerOptions
                    .OrderBy(a => a.SortOrder)
                    .Select(a => new AnswerOptionDto(a.Id, a.QuestionId, a.Context))
                    .ToList()))
            .FirstOrDefaultAsync();

    public async Task<IReadOnlyList<QuestionDto>> GetByQuizIdAsync(Guid quizId) =>
        await db.Questions
            .AsNoTracking()
            .Where(q => q.QuizId == quizId)
            .Select(q => new QuestionDto(q.Id, q.Context, q.Explanation, q.CorrectAnswerId,
                q.AnswerOptions
                    .OrderBy(a => a.SortOrder)
                    .Select(a => new AnswerOptionDto(a.Id, a.QuestionId, a.Context))
                    .ToList()))
            .ToListAsync();
}
