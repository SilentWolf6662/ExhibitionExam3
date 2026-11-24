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

        builder.HasKey(q => q.Id); // FactPage har et guid Id
        builder.Property(q => q.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(q => q.Title).IsRequired();

        // Koblingen til udstillinger ejes af FactPage og ligger i tabellen FactPageExhibitions.
        // ExhibitionId peger på Core-servicen, så der er ingen fremmednøgle på den
        builder.OwnsMany(q => q.FactPageExhibitions, e =>
        {
            e.ToTable("FactPageExhibitions");
            e.WithOwner().HasForeignKey("FactPageId");
            e.HasKey("FactPageId", nameof(FactPageExhibition.ExhibitionId));
            e.HasIndex(x => x.ExhibitionId); // Hurtigt opslag på udstilling
        });

        // EF skal bruge den private liste _factPageExhibitions, da FactPageExhibitions kun kan læses
        builder.Navigation(q => q.FactPageExhibitions)
            .HasField("_factPageExhibitions")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
