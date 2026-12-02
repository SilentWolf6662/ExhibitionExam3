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

        // Farvetemaet. Eksisterende rækker får standard-temaet, når kolonnen tilføjes
        builder.Property(e => e.Theme)
            .IsRequired()
            .HasMaxLength(Core.DomainLib.Entities.Exhibition.MaxThemeLength)
            .HasDefaultValue(Core.DomainLib.Entities.Exhibition.DefaultTheme);

        // Optimistisk concurrency: UPDATE ... WHERE Version = <den hentede version>.
        // Rammer den 0 rækker, har en anden gemt imellem, og EF kaster DbUpdateConcurrencyException
        builder.Property(e => e.Version).IsConcurrencyToken();

        // Faktabokse er ikke koblet til udstillingen i domænet endnu, så de gemmes ikke her
        //builder.Ignore(e => e.FactBoxes);
    }
}
