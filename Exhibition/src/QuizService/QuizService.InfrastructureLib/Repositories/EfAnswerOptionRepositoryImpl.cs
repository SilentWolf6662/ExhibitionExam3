using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using QuizService.InfrastructureLib.Persistence;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IAnswerOptionRepository (MySQL/MariaDB)
/// </summary>

public class EfAnswerOptionRepositoryImpl(QuizServiceDbContext db) : IAnswerOptionRepository
{
    public async Task AddAsync(AnswerOption answerOption)
    {
        db.AnswerOptions.Add(answerOption);
        await db.SaveChangesAsync();
    }

    // Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<AnswerOption?> GetByIdAsync(Guid id) =>
        await db.AnswerOptions.FindAsync(id);

    public async Task UpdateAsync(AnswerOption answerOption) =>
        await db.SaveChangesAsync();

    public async Task DeleteAsync(AnswerOption answerOption)
    {
        db.AnswerOptions.Remove(answerOption);
        await db.SaveChangesAsync();
    }
}
