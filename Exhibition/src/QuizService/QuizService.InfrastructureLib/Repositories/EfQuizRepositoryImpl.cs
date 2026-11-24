using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence;
using Microsoft.EntityFrameworkCore;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IQuizRepository (MySQL/MariaDB)
/// </summary>

public class EfQuizRepositoryImpl(QuizServiceDbContext db) : IQuizRepository
{
    public async Task AddAsync(Quiz quiz)
    {
        db.Quizzes.Add(quiz);
        await db.SaveChangesAsync();
    }

    // Tracked og med spørgsmål og svarmuligheder, da quizzen ejer dem
    public async Task<Quiz?> GetByIdAsync(Guid id) =>
        await db.Quizzes
            .Include(q => q.questions)
            .ThenInclude(q => q.AnswerOptions)
            .FirstOrDefaultAsync(q => q.Id == id);

    public async Task UpdateAsync(Quiz quiz) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(Quiz quiz)
    {
        db.Quizzes.Remove(quiz);
        await db.SaveChangesAsync();
    }
}

