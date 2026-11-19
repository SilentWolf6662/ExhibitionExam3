using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using QuizService.InfrastructureLib.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IQuizRepository (MySQL/MariaDB)
/// </summary>

//public class EfQuizRepositoryImpl(QuizServiceDbContext db) : IQuizRepository
//{
    //public async Task AddAsync(Quiz quiz)
    //{
    //    db.Quiz.Add(quiz);
    //    await db.SaveChangesAsync();
    //}

    //// Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    //public async Task<Quiz?> GetByIdAsync(Guid id) =>
    //    await db.Quiz.FindAsync(id);

    //public async Task UpdateAsync(Quiz quiz) =>
    //    await db.SaveChangesAsync();

    //public async Task DeleteAsync(Quiz quiz)
    //{
    //    db.Quiz.Remove(quiz);
    //    await db.SaveChangesAsync();
    //}
//}

