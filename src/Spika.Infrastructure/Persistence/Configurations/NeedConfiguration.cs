using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class NeedConfiguration : IEntityTypeConfiguration<Need>
{
    public void Configure(EntityTypeBuilder<Need> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

            builder.Property(n => n.ItemName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(n => n.AgeGroup)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(n => n.Version)
                .IsRowVersion();

            builder.Ignore(n => n.Status);

            builder.HasMany(n => n.DonationItems)
                .WithOne(n => n.Need)
                .HasForeignKey(n => n.NeedId)
                .OnDelete(DeleteBehavior.SetNull);

    }
}