

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Souqify.Domain.Entities;

namespace Souqify.Infrastructure.Configurations
{
    public class ProductSpecValueConfiguration : IEntityTypeConfiguration<ProductSpecValue>
    {
        public void Configure(EntityTypeBuilder<ProductSpecValue> builder)
        {
            builder.Property(psv => psv.NumberValue).HasPrecision(12, 3);
            builder.Property(psv => psv.TextValue).HasMaxLength(200);

            // Exactly one of OptionId, NumberValue, BoolValue, TextValue is filled. The other 3 must be null.
            builder.ToTable("ProductSpecValues", t => t.HasCheckConstraint("CK_ProductSpecValues_ExactlyOneValue",
                "num_nonnulls(\"OptionId\", \"NumberValue\", \"BoolValue\", \"TextValue\") = 1"));

            // One row per answer. A MultiOption answer has one row per choice, so OptionId is part of the index.
            // OptionId is null for Number, Boolean and Text answers. AreNullsDistinct(false) makes those nulls equal, so a product can't get two vram_gb rows.
            builder.HasIndex(psv => new { psv.ProductId, psv.SpecAttributeId, psv.OptionId }).IsUnique().AreNullsDistinct(false);

            // CAT-5 option filters: sorted by question then option, so "which products have rtx-5070?" jumps straight to those rows.
            // IncludeProperties keeps ProductId inside the index, so Postgres gets the product without opening the table row.
            builder.HasIndex(psv => new { psv.SpecAttributeId, psv.OptionId }).IncludeProperties(psv => psv.ProductId);

            // CAT-5 number filters: sorted by question then number, so "vram_gb from 12 to 16" reads one range of the index.
            builder.HasIndex(psv => new { psv.SpecAttributeId, psv.NumberValue }).IncludeProperties(psv => psv.ProductId);

            builder.HasOne(psv => psv.Product)
                .WithMany(p => p.SpecValues)
                .HasForeignKey(psv => psv.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(psv => psv.SpecAttribute)
                .WithMany()
                .HasForeignKey(psv => psv.SpecAttributeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(psv => psv.Option)
                .WithMany()
                .HasForeignKey(psv => psv.OptionId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
