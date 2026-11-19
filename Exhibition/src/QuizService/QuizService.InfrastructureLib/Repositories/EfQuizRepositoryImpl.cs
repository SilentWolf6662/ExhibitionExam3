using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence;
using System;
using System.Collections.Generic;
using System.Text;
using QuizService.InfrastructureLib.Persistence;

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

    // Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<Quiz?> GetByIdAsync(Guid id) =>
        await db.Quizzes.FindAsync(id);

    public async Task UpdateAsync(Quiz quiz) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(Quiz quiz)
    {
        db.Quizzes.Remove(quiz);
        await db.SaveChangesAsync();
    }
}

