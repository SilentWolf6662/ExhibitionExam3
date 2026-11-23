using Microsoft.EntityFrameworkCore;
using QuizService.FacadeLib.Queries.DTOs;
using QuizService.FacadeLib.Queries.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using QuizService.InfrastructureLib.Persistence;

namespace QuizService.InfrastructureLib.QueryHandlers;
public class EfPlayerQueryHandlerImpl(QuizServiceDbContext db) : IPlayerQueries
{
    public async Task<IReadOnlyList<PlayerDto>> GetAllAsync() =>
        await db.Players
            .AsNoTracking()
            .Select(p => new PlayerDto(p.Id, p.QuizId))
            .ToListAsync();

    public async Task<PlayerDto?> GetPlayerByIdAsync(Guid id) =>
        await db.Players
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PlayerDto(p.Id, p.QuizId))
            .FirstOrDefaultAsync();
}
