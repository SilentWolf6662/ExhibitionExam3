using Microsoft.EntityFrameworkCore;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence;

namespace QuizService.InfrastructureLib.QueryHandlers;

public class EfAnswerOptionQueryHandlerImpl(QuizServiceDbContext db) : IAnswerOptionQueries
{
    public async Task<IReadOnlyList<AnswerOptionDto>> GetAllAsync() =>
        await db.AnswerOptions
            .AsNoTracking()
            .OrderBy(a => a.QuestionId).ThenBy(a => a.SortOrder)
            .Select(a => new AnswerOptionDto(a.Id, a.QuestionId, a.Context))
            .ToListAsync();

    public async Task<AnswerOptionDto?> GetAnswerOptionByIdAsync(Guid id) =>
        await db.AnswerOptions
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AnswerOptionDto(a.Id, a.QuestionId, a.Context))
            .FirstOrDefaultAsync();
}
