using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class MebSchoolConfiguration : IEntityTypeConfiguration<MebSchool>
{
    public void Configure(EntityTypeBuilder<MebSchool> builder)
    {
        builder.HasKey(m => m.Id);

        builder.Property(m => m.InstitutionCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(m => m.InstitutionCode)
            .IsUnique();

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Type)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(m => m.Province)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.District)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(m => m.Address)
            .HasMaxLength(500);

        builder.Property(m => m.Internet)
            .HasMaxLength(100);

        builder.Property(m => m.Heating)
            .HasMaxLength(200);

        builder.Property(m => m.SourceUrl)
            .HasMaxLength(300);

        builder.Ignore(m => m.HasInternet);
        builder.Ignore(m => m.IsDigitallyReady);

        // Yönetici listesindeki il/ilçe filtresi ve SEGE sıralaması
        builder.HasIndex(m => new { m.Province, m.District });

        builder.Property(m => m.Version)
            .IsRowVersion();
    }
}
