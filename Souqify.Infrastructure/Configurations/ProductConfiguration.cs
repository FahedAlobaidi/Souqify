using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Souqify.Domain.Entities;

namespace Souqify.Infrastructure.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            
            builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
            builder.Property(p => p.Description).HasMaxLength(2000).IsRequired();
            builder.Property(p => p.Brand).HasMaxLength(100).IsRequired();
            builder.Property(p=>p.BasePrice).HasPrecision(18, 2);

            // CAT-7 search: a shadow property (the Product class has no SearchText).
            // Postgres fills it by itself on every insert/update: Brand + Name + MPN, each one cleaned
            // (lower-case, only letters and numbers), with one space between the three.
            // "RTX-5070 Ti" becomes "rtx5070ti", so "rtx5070" and "rtx 5070" both find it.
            builder.Property<string>("SearchText")
                .HasComputedColumnSql(
                    "lower(regexp_replace(\"Brand\", '[^[:alnum:]]', '', 'g')) || ' ' || " +
                    "lower(regexp_replace(\"Name\", '[^[:alnum:]]', '', 'g')) || ' ' || " +
                    "lower(regexp_replace(coalesce(\"ManufacturerPartNumber\", ''), '[^[:alnum:]]', '', 'g'))",
                    stored: true);

            // The trigram index: pg_trgm cuts SearchText into 3-letter pieces,
            // so LIKE '%piece%' finds the products without reading every row.
            builder.HasIndex("SearchText")
                .HasMethod("GIN")
                .HasOperators("gin_trgm_ops");

            // CAT-7: the "was" price. Null = no sale. Same money type as BasePrice.
            builder.Property(p => p.CompareAtPrice).HasPrecision(18, 2);

            builder.ToTable("Products", t =>
            {
                t.HasCheckConstraint("CK_BasePrice_MoreThanZero", "\"BasePrice\" > 0");
                // CAT-7: a "was" price must be above the price the customer pays now.
                t.HasCheckConstraint("CK_CompareAtPrice_MoreThanBasePrice", "\"CompareAtPrice\" IS NULL OR \"CompareAtPrice\" > \"BasePrice\"");
            });

            // CAT-7: the maker's part number, optional. One maker never uses the same number twice,
            // so the pair (Brand, MPN) is unique. Products with no MPN are left out of the index.
            builder.Property(p => p.ManufacturerPartNumber).HasMaxLength(50);
            builder.HasIndex(p => new { p.Brand, p.ManufacturerPartNumber })
                .IsUnique()
                .HasFilter("\"ManufacturerPartNumber\" IS NOT NULL");
            builder.Property(p => p.IsActive).HasDefaultValue(true);
            builder.Property(p => p.IsFeatured).HasDefaultValue(false);
            builder.Property(p => p.CreatedAt).HasDefaultValueSql("now()");
            builder.Property(p => p.RowVersion).IsRowVersion();


            builder.HasMany(p => p.Variants)
                .WithOne(v => v.Product)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(p => p.ProductImages)
                .WithOne(i => i.Product)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.CartItems)
                .WithOne(ci => ci.Product)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
