using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;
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

    // Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<Question?> GetByIdAsync(Guid id) =>
        await db.Questions.FindAsync(id);

    public async Task UpdateAsync(Question question) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(Question question)
    {
        db.Questions.Remove(question);
        await db.SaveChangesAsync();
    }
}
