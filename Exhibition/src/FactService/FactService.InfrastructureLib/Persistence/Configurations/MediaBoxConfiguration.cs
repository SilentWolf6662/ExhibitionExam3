using FactService.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for MediaBox
/// </summary>
public class MediaBoxConfiguration : IEntityTypeConfiguration<MediaBox>
{
    public void Configure(EntityTypeBuilder<MediaBox> builder)
    {
        builder.ToTable("MediaBoxes");

        builder.HasKey(fb => fb.Id); // Fact har et guid Id
        builder.Property(fb => fb.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(fb => fb.Context).IsRequired(false);

        builder.Property(fb => fb.MediaUrl).IsRequired(false);

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(fb => fb.Version).IsConcurrencyToken();
    }
}