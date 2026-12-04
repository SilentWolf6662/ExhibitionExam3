using FactService.DomainLib.Entities;
using System.Text.Json;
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
        builder.Property(fb => fb.IsPublished);

        // Den udgivne udgave gemmes som JSON i én kolonne. Den læses og skrives altid samlet
        builder.Property(fb => fb.Published)
            .HasConversion(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<PublishedFactPage>(v, (JsonSerializerOptions?)null))
            .HasColumnType("longtext");

        // Forsiden, hvis faktasiden er en underside. Ingen fremmednøgle, så en forside kan slettes uden at slette undersiderne
        builder.Property(fb => fb.ParentFactPageId);
        builder.HasIndex(fb => fb.ParentFactPageId);

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(fb => fb.Version).IsConcurrencyToken();

        // Koblingen til udstillinger ejes af FactPage og ligger i tabellen FactPageExhibitions.
        // ExhibitionId peger på Core-servicen, så der er ingen fremmednøgle på den
        builder.OwnsMany(fb => fb.FactPageExhibitions, e =>
        {
            e.ToTable("FactPageExhibitions");
            e.WithOwner().HasForeignKey("FactPageId");
            e.HasKey("FactPageId", nameof(FactPageExhibition.ExhibitionId));
            // Id'et kommer fra domænet. Uden denne linje tror EF, at databasen laver det, og gemmer nye rækker som UPDATE i stedet for INSERT
            e.Property(x => x.ExhibitionId).ValueGeneratedNever();
            e.HasIndex(x => x.ExhibitionId); // Hurtigt opslag på udstilling
        });

        // En quiz ejer sine spørgsmål: slettes quizzen, slettes spørgsmålene også
        builder.HasMany(fb => fb.FactBoxes)
            .WithOne()
            .HasForeignKey(q => q.FactPageId)
            .OnDelete(DeleteBehavior.Cascade);

        // Faktasiden ejer også sine mediebokse: slettes faktasiden, slettes medieboksene også
        builder.HasMany(fb => fb.MediaBoxes)
            .WithOne()
            .HasForeignKey(m => m.FactPageId)
            .OnDelete(DeleteBehavior.Cascade);

        // EF skal bruge den private liste _mediaBoxes
        builder.Navigation(fb => fb.MediaBoxes)
            .HasField("_mediaBoxes")
            .UsePropertyAccessMode(PropertyAccessMode.Field);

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
