using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Internal;
using QuizService.DomainLib.Entities;

namespace QuizService.InfrastructureLib.Persistence;

/// <summary>
/// EF Core database for Quiz-servicen (MySQL nu, MariaDB senere)
/// </summary>
public class QuizServiceDbContext(DbContextOptions<QuizServiceDbContext> options) : DbContext(options)
{
    public DbSet<Quiz> Quizzes => Set<Quiz>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AnswerOption> AnswerOptions => Set<AnswerOption>();
    public DbSet<Player> Players => Set<Player>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Henter alle IEntityTypeConfiguration-klasser fra Persistence/Configurations
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(QuizServiceDbContext).Assembly);
    }
}
