using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Province)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.Version)
            .IsRowVersion();

        builder.HasMany(u => u.Deliveries)
            .WithOne(u => u.Warehouse)
            .HasForeignKey(u => u.WarehouseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}