using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.DomainLib.Entities;

namespace QuizService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for AnswerOption. Relationen til Question står i QuestionConfiguration
/// </summary>
public class AnswerOptionConfiguration : IEntityTypeConfiguration<AnswerOption>
{
    public void Configure(EntityTypeBuilder<AnswerOption> builder)
    {
        builder.ToTable("AnswerOptions");

        builder.HasKey(a => a.Id); // Svarmulighed har et guid Id
        builder.Property(a => a.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(a => a.Context).IsRequired();
        builder.Property(a => a.SortOrder);
    }
}
