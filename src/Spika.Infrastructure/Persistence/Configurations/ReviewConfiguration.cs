using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Spika.Domain.Entities;

namespace Spika.Infrastructure.Persistence.Configurations;

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Comment)
            .HasMaxLength(500);

        builder.Property(u => u.Version)
            .IsRowVersion();
    }
}