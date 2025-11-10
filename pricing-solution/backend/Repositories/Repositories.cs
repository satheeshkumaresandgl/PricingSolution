
using Microsoft.EntityFrameworkCore;
using PricingApi.Data;
using PricingApi.Models;

namespace PricingApi.Services
{
    public interface IProductRepository
    {
        Task<Product?> GetBySkuAsync(string sku);
        Task<List<Product>> GetBySkusAsync(IEnumerable<string> skus);
        Task<List<Product>> GetAllAsync();
    }

    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _ctx;
        public ProductRepository(AppDbContext ctx) { _ctx = ctx; }

        public Task<Product?> GetBySkuAsync(string sku) =>
            _ctx.Products.FirstOrDefaultAsync(p => p.Sku == sku);

        public Task<List<Product>> GetBySkusAsync(IEnumerable<string> skus) =>
            _ctx.Products.Where(p => skus.Contains(p.Sku)).ToListAsync();

        public Task<List<Product>> GetAllAsync() => _ctx.Products.ToListAsync();
    }

    public interface IDiscountRuleRepository
    {
        Task<List<DiscountRule>> GetActiveRules();
    }

    public class DiscountRuleRepository : IDiscountRuleRepository
    {
        private readonly AppDbContext _ctx;
        public DiscountRuleRepository(AppDbContext ctx) { _ctx = ctx; }

        public Task<List<DiscountRule>> GetActiveRules() =>
            _ctx.DiscountRules.Include(d=>d.Products).Where(d => d.IsActive).OrderBy(d=>d.Priority).ToListAsync();
    }
}
