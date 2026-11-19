using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IQuizRepository (MySQL/MariaDB)
/// </summary>

public class EfQuizRepositoryImpl(CoreDbContext db) : IQuizRepository
{
    public async Task AddAsync(Quiz exhibition)
    {
        db.Exhibitions.Add(exhibition);
        await db.SaveChangesAsync();
    }

    // Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<Quiz?> GetByIdAsync(Guid id) =>
        await db.Quiz.FindAsync(id);

    public async Task UpdateAsync(Quiz exhibition) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(Quiz exhibition)
    {
        db.Quiz.Remove(exhibition);
        await db.SaveChangesAsync();
    }
}

