using Microsoft.EntityFrameworkCore;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IQuestionRepository (MySQL/MariaDB)
/// </summary>
public class EfQuestionRepositoryImpl(QuizServiceDbContext db) : IQuestionRepository
{
    public async Task AddAsync(Question question)
    {
        db.Questions.Add(question);
        await db.SaveChangesAsync();
    }

    // Tracked og med svarmuligheder, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<Question?> GetByIdAsync(Guid id) =>
        await db.Questions
            .Include(q => q.AnswerOptions)
            .FirstOrDefaultAsync(q => q.Id == id);

    public async Task<Question?> GetByAnswerOptionIdAsync(Guid answerOptionId) =>
        await db.Questions
            .Include(q => q.AnswerOptions)
            .FirstOrDefaultAsync(q => q.AnswerOptions.Any(a => a.Id == answerOptionId));

    public async Task UpdateAsync(Question question) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(Question question)
    {
        db.Questions.Remove(question);
        await db.SaveChangesAsync();
    }
}
