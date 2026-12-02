using Core.DomainLib.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.InfrastructureLib.Persistence.Configurations;

/// <summary>
/// Tabel-mapping for Administrator
/// </summary>
public class AdministratorConfiguration : IEntityTypeConfiguration<Administrator>
{
    public void Configure(EntityTypeBuilder<Administrator> builder)
    {
        builder.ToTable("Administrators");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever(); // Id laves i domænet (Guid.NewGuid)

        builder.Property(a => a.Username).IsRequired().HasMaxLength(50);
        builder.HasIndex(a => a.Username).IsUnique(); // Databasen sikrer også, at brugernavnet er unikt

        builder.Property(a => a.PasswordHash).IsRequired().HasMaxLength(200);
    }
}
