using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.InfrastructureLib.Persistence.Configurations;

using Core.DomainLib.Entities;

/// <summary>
/// Tabel-mapping for Exhibition
/// </summary>
public class ExhibitionConfiguration : IEntityTypeConfiguration<Exhibition>
{
    public void Configure(EntityTypeBuilder<Exhibition> builder)
    {
        builder.ToTable("Exhibitions");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever(); // Id laves i domænet (Guid.NewGuid)

        builder.Property(e => e.Title).IsRequired();
        builder.Property(e => e.Description).IsRequired();

        // Faktabokse er ikke koblet til udstillingen i domænet endnu, så de gemmes ikke her
        builder.Ignore(e => e.FactBoxes);
    }
}
