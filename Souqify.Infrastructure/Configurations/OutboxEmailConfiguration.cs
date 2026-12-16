

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Souqify.Domain.Entities;

namespace Souqify.Infrastructure.Configurations
{
    public class OutboxEmailConfiguration : IEntityTypeConfiguration<OutboxEmail>
    {
        public void Configure(EntityTypeBuilder<OutboxEmail> builder)
        {
            builder.Property(oe => oe.ToEmail).IsRequired().HasMaxLength(256);
            builder.Property(oe => oe.Subject).IsRequired().HasMaxLength(300);
            builder.Property(oe => oe.Body).IsRequired();

            // Enum stored as readable text, so a row inserted by hand in pgAdmin just says 'Pending'
            builder.Property(oe => oe.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(oe => oe.RowVersion).IsRowVersion();

            // The job reads the waiting rows oldest first, so the index is sorted by Status, then CreatedAt
            builder.HasIndex(oe => new { oe.Status, oe.CreatedAt });

            // Many emails to one order. No navigation property: an email never needs to load its order
            builder.HasOne<Order>()
                .WithMany()
                .HasForeignKey(oe => oe.OrderId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
