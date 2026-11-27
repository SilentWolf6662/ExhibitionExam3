using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.InfrastructureLib.Persistence.Configurations;

using Core.DomainLib.Entities;

/// <summary>
/// Tabel-mapping for Highscore
/// </summary>
public class HighscoreConfiguration : IEntityTypeConfiguration<Highscore>
{
    public void Configure(EntityTypeBuilder<Highscore> builder)
    {
        builder.ToTable("Highscores");

        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).ValueGeneratedNever(); // Id = PlayerId fra QuizService

        builder.Property(h => h.QuizId).IsRequired();
        builder.HasIndex(h => h.QuizId); // Hurtigt opslag på top-listen for en quiz

        // Beregnes ud fra de andre felter, så de gemmes ikke
        builder.Ignore(h => h.PlayerNumber);
        builder.Ignore(h => h.ScorePercentage);
    }
}