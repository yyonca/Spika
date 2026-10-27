using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
{
    public void Configure(EntityTypeBuilder<Delivery> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Version)
            .IsRowVersion();

        builder.HasMany(u => u.Stops)
            .WithOne(u => u.Delivery)
            .HasForeignKey(u => u.DeliveryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}