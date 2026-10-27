using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class DonationStatusHistoryConfiguration : IEntityTypeConfiguration<DonationStatusHistory>
{
    public void Configure(EntityTypeBuilder<DonationStatusHistory> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.OldStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(u => u.NewStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(u => u.Reason)
            .HasMaxLength(500);

        builder.Property(u => u.Version)
            .IsRowVersion();
    }
}