using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Souqify.Domain.Entities;
using Souqify.Infrastructure.Identity;


namespace Souqify.Infrastructure
{
    public class SouqifyDbContext: IdentityDbContext<ApplicationUser,IdentityRole<Guid>,Guid>
    {
        public DbSet<Product> Products { get; set; }

        public DbSet<ProductVariant> ProductVariants { get; set; }

        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<CategorySpec> CategorySpecs { get; set; }

        public DbSet<SpecAttribute> SpecAttributes { get; set; }

        public DbSet<SpecOption> SpecOptions { get; set; }

        public DbSet<ProductSpecValue> ProductSpecValues { get; set; }

        public DbSet<OutboxEmail> OutboxEmails { get; set; }

        public SouqifyDbContext(DbContextOptions<SouqifyDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // CAT-7 search: switch on the pg_trgm module (3-letter pieces), used by the products SearchText index
            modelBuilder.HasPostgresExtension("pg_trgm");
            modelBuilder.Entity<ApplicationUser>().OwnsOne(user => user.Address);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SouqifyDbContext).Assembly);
        }
    }
}
