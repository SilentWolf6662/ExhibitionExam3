using FactService.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for FactPage
/// </summary>
public class FactPageConfiguration : IEntityTypeConfiguration<FactPage>
{
    public void Configure(EntityTypeBuilder<FactPage> builder)
    {
        builder.ToTable("FactPages");

        builder.HasKey(fb => fb.Id); // FactPage har et guid Id
        builder.Property(fb => fb.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(fb => fb.Title).IsRequired();

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(fb => fb.Version).IsConcurrencyToken();

        // Koblingen til udstillinger ejes af FactPage og ligger i tabellen FactPageExhibitions.
        // ExhibitionId peger på Core-servicen, så der er ingen fremmednøgle på den
        builder.OwnsMany(fb => fb.FactPageExhibitions, e =>
        {
            e.ToTable("FactPageExhibitions");
            e.WithOwner().HasForeignKey("FactPageId");
            e.HasKey("FactPageId", nameof(FactPageExhibition.ExhibitionId));
            e.HasIndex(x => x.ExhibitionId); // Hurtigt opslag på udstilling
        });

        // En quiz ejer sine spørgsmål: slettes quizzen, slettes spørgsmålene også
        builder.HasMany(fb => fb.FactBoxes)
            .WithOne()
            .HasForeignKey(q => q.FactPageId)
            .OnDelete(DeleteBehavior.Cascade);

        // EF skal bruge den private liste _factBoxes
        builder.Navigation(fb => fb.FactBoxes)
            .HasField("_factBoxes")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

        // EF skal bruge den private liste _factPageExhibitions, da FactPageExhibitions kun kan læses
        builder.Navigation(fb => fb.FactPageExhibitions)
            .HasField("_factPageExhibitions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
