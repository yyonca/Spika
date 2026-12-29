using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class SchoolConfiguration : IEntityTypeConfiguration<School>
{
    public void Configure(EntityTypeBuilder<School> builder)
    {
        builder.HasIndex(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Type)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(s => s.Province)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.District)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.MebCode)
            .HasMaxLength(20);

        // Aynı MEB okulu ikinci kez kaydedilemez
        builder.HasIndex(s => s.MebCode)
            .IsUnique()
            .HasFilter("\"MebCode\" IS NOT NULL");

        builder.Property(s => s.Version)
            .IsRowVersion();

        builder.HasMany(s => s.Needs)
            .WithOne(n => n.School)
            .HasForeignKey(n => n.SchoolId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Donations)
            .WithOne(d => d.School)
            .HasForeignKey(d => d.SchoolId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Reservations)
            .WithOne(r => r.School)
            .HasForeignKey(r => r.SchoolId)
            .OnDelete(DeleteBehavior.Restrict);

    }
}