using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.DomainLib.Entities;

namespace QuizService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for Question
/// </summary>
public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");

        builder.HasKey(q => q.Id); // Spørgsmålet har et guid Id
        builder.Property(q => q.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(q => q.Context).IsRequired();
        builder.Property(q => q.Explanation).IsRequired().HasMaxLength(Question.MaxExplanationLength);

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(q => q.Version).IsConcurrencyToken();

        // Et spørgsmål ejer sine svarmuligheder: slettes spørgsmålet, slettes de også
        builder.HasMany(q => q.AnswerOptions)
            .WithOne()
            .HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        // EF skal bruge den private liste _answerOptions, da AnswerOptions kun kan læses
        builder.Navigation(q => q.AnswerOptions)
            .HasField("_answerOptions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
