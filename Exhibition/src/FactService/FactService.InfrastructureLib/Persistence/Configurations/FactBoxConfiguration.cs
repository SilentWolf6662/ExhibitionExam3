using FactService.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FactService.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for FactBox
/// </summary>
public class FactBoxConfiguration : IEntityTypeConfiguration<FactBox>
{
    public void Configure(EntityTypeBuilder<FactBox> builder)
    {
        builder.ToTable("Facts");

        builder.HasKey(fb => fb.Id); // Fact har et guid Id
        builder.Property(fb => fb.Id).ValueGeneratedNever(); // Det Id laves i domænet (Guid.NewGuid)

        builder.Property(fb => fb.Title).IsRequired(false);

        builder.Property(fb => fb.Content).IsRequired(false);

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>, ellers DbUpdateConcurrencyException
        builder.Property(fb => fb.Version).IsConcurrencyToken();
    }
}