using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Topic)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.MeetingLink)
            .HasMaxLength(500);

        builder.Property(u => u.Version)
            .IsRowVersion();
    
        builder.HasOne(u => u.Review)
            .WithOne(u => u.Reservation)
            .HasForeignKey<Review>(u => u.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);
    
    }
}