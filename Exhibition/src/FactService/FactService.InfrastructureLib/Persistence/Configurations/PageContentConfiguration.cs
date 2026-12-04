using FactService.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for PageContent. Én række pr. fast side, med sidens nøgle som primærnøgle
/// </summary>
public class PageContentConfiguration : IEntityTypeConfiguration<PageContent>
{
    public void Configure(EntityTypeBuilder<PageContent> builder)
    {
        builder.ToTable("PageContents");

        builder.HasKey(p => p.Key);
        builder.Property(p => p.Key).HasMaxLength(50).ValueGeneratedNever();

        // Hele sidens indhold som JSON. "longtext", så mange historier kan være der.
        // Json er det udgivne indhold, DraftJson er kladden. Begge kan mangle (null)
        builder.Property(p => p.Json).HasColumnType("longtext");
        builder.Property(p => p.DraftJson).HasColumnType("longtext");

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(p => p.Version).IsConcurrencyToken();
    }
}
