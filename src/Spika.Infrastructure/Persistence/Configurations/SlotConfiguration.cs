using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class SlotConfiguration : IEntityTypeConfiguration<Slot>
{
    public void Configure(EntityTypeBuilder<Slot> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Version)
            .IsRowVersion();

        builder.HasOne(u => u.Reservation)
            .WithOne(u => u.Slot)
            .HasForeignKey<Reservation>(u => u.SlotId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}