using Microsoft.EntityFrameworkCore;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using QuizService.InfrastructureLib.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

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
            .Select(q => new QuizDto(q.Id, q.Title))
            .ToListAsync();

    public async Task<QuizDto?> GetQuizByIdAsync(Guid id) =>
        await db.Quizzes
            .AsNoTracking()
            .Where(q => q.Id == id)
            .Select(q => new QuizDto(q.Id, q.Title))
            .FirstOrDefaultAsync();
}
