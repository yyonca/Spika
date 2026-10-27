using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class MentorConfiguration : IEntityTypeConfiguration<Mentor>
{
    public void Configure(EntityTypeBuilder<Mentor> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Expertise)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.GradeLevels)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Version)
            .IsRowVersion();

        builder.HasMany(u => u.Slots)
            .WithOne(u => u.Mentor)
            .HasForeignKey(u => u.MentorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}