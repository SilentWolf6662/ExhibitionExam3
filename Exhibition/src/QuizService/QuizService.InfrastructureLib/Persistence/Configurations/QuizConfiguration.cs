using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuizService.DomainLib.Entities;

namespace QuizService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for Quiz
/// </summary>
public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
{
    public void Configure(EntityTypeBuilder<Quiz> builder)
    {
        builder.ToTable("Quizzes");

        builder.HasKey(q => q.Id); // Quiz har et guid Id
        builder.Property(q => q.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(q => q.Title).IsRequired();

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(q => q.Version).IsConcurrencyToken();

        // Koblingen til udstillinger ejes af quizzen og ligger i tabellen QuizExhibitions.
        // ExhibitionId peger på Core-servicen, så der er ingen fremmednøgle på den
        builder.OwnsMany(q => q.QuizExhibitions, e =>
        {
            e.ToTable("QuizExhibitions");
            e.WithOwner().HasForeignKey("QuizId");
            e.HasKey("QuizId", nameof(QuizExhibition.ExhibitionId));
            // Id'et kommer fra domænet. Uden denne linje tror EF, at databasen laver det, og gemmer nye rækker som UPDATE i stedet for INSERT
            e.Property(x => x.ExhibitionId).ValueGeneratedNever();
            e.HasIndex(x => x.ExhibitionId); // Hurtigt opslag på udstilling
        });

        // En quiz ejer sine spørgsmål: slettes quizzen, slettes spørgsmålene også
        builder.HasMany(q => q.Questions)
            .WithOne()
            .HasForeignKey(q => q.QuizId)
            .OnDelete(DeleteBehavior.Cascade);

        // EF skal bruge den private liste _questions
        builder.Navigation(q => q.Questions)
            .HasField("_questions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // EF skal bruge den private liste _quizExhibitions, da QuizExhibitions kun kan læses
        builder.Navigation(q => q.QuizExhibitions)
            .HasField("_quizExhibitions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}