using Exhibition.SharedKernelLib.Exceptions;
using Microsoft.EntityFrameworkCore;
using QuizService.ApplicationLib.Repositories;
using QuizService.DomainLib.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using QuizService.InfrastructureLib.Persistence;

namespace QuizService.InfrastructureLib.Repositories;

/// <summary>
/// EF Core-implementering af IPlayerRepository (MySQL/MariaDB)
/// </summary>

public class EfPlayerRepositoryImpl(QuizServiceDbContext db) : IPlayerRepository
{
    public async Task AddAsync(Player player)
    {
        db.Players.Add(player);
        await db.SaveChangesAsync();
    }

    // Tracked, så EF selv opdager ændringer når UpdateAsync gemmer
    public async Task<Player?> GetByIdAsync(Guid id) =>
        await db.Players.FindAsync(id);

    // Versionen tælles op, og EF gemmer kun hvis den i databasen stadig er den hentede (se PlayerConfiguration)
    public async Task UpdateAsync(Player player)
    {
        db.Entry(player).Property(e => e.Version).CurrentValue++;

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConcurrencyException("Spilleren er ændret eller slettet imens. Hent den igen og prøv igen");
        }
    }

    public async Task DeleteAsync(Player player)
    {
        db.Players.Remove(player);
        await db.SaveChangesAsync();
    }
}
