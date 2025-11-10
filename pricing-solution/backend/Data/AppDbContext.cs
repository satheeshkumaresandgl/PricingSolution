
using Microsoft.EntityFrameworkCore;
using PricingApi.Models;

namespace PricingApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<DiscountRule> DiscountRules { get; set; } = null!;
        public DbSet<DiscountRuleProduct> DiscountRuleProducts { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().HasIndex(p => p.Sku).IsUnique();
            modelBuilder.Entity<DiscountRuleProduct>().HasKey(d => new { d.DiscountRuleId, d.ProductId });
            modelBuilder.Entity<DiscountRuleProduct>()
                .HasOne(d => d.DiscountRule)
                .WithMany(r => r.Products)
                .HasForeignKey(d => d.DiscountRuleId);
            modelBuilder.Entity<DiscountRuleProduct>()
                .HasOne(d => d.Product)
                .WithMany()
                .HasForeignKey(d => d.ProductId);
        }
    }
}
