using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class DonationConfiguration : IEntityTypeConfiguration<Donation>
{
    public void Configure(EntityTypeBuilder<Donation> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.PackageCode)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(u => u.PackageCode)
            .IsUnique();

        builder.Property(u => u.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(u => u.CargoCompany)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(u => u.TrackingNumber)
            .HasMaxLength(50);

        builder.Property(u => u.TrackingCheck)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne(u => u.TrackingCheckedBy)
            .WithMany()
            .HasForeignKey(u => u.TrackingCheckedById)
            .OnDelete(DeleteBehavior.SetNull);

        // Gecikme ve otomatik iptal sorguları duruma ve oluşturulma tarihine göre süzer
        builder.HasIndex(u => new { u.Status, u.CreatedAt });

        builder.Property(u => u.Version)
            .IsRowVersion();

        builder.HasMany(u => u.DonationItems)
            .WithOne(u => u.Donation)
            .HasForeignKey(u => u.DonationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}