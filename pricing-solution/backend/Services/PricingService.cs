
using PricingApi.Services.DTOs;
using PricingApi.Rules;
using PricingApi.Models;

namespace PricingApi.Services
{
    public interface IPricingService
    {
        Task<PriceResultDto> CalculateAsync(IEnumerable<BasketItemDto> items);
        Task<List<Product>> GetProductsAsync();
    }

    public class PricingService : IPricingService
    {
        private readonly IProductRepository _productRepo;
        private readonly Func<IEnumerable<IDiscountRule>> _ruleFactory;

        public PricingService(IProductRepository productRepo, Func<IEnumerable<IDiscountRule>> ruleFactory)
        {
            _productRepo = productRepo;
            _ruleFactory = ruleFactory;
        }

        public async Task<PriceResultDto> CalculateAsync(IEnumerable<BasketItemDto> items)
        {
            var skus = items.Select(i => i.sku).Distinct(StringComparer.OrdinalIgnoreCase);
            var products = await _productRepo.GetBySkusAsync(skus);
            var skuToProduct = products.ToDictionary(p => p.Sku, StringComparer.OrdinalIgnoreCase);

            var basketLines = new Dictionary<int, BasketLine>();
            foreach (var it in items)
            {
                if (!skuToProduct.TryGetValue(it.sku, out var prod)) throw new ArgumentException($"Unknown SKU: {it.sku}");
                if (it.quantity <= 0) continue;
                if (!basketLines.TryGetValue(prod.Id, out var line))
                    basketLines[prod.Id] = new BasketLine { Product = prod, Quantity = it.quantity };
                else
                    basketLines[prod.Id].Quantity += it.quantity;
            }

            decimal subtotal = basketLines.Values.Sum(l => l.Product.Price * l.Quantity);
            decimal totalDiscount = 0m;
            var applied = new List<AppliedDiscountDto>();

            var rules = _ruleFactory().OrderBy(r => r.Priority).ToList();
            foreach (var r in rules)
            {
                var res = r.Apply(basketLines);
                if (res == null) continue;
                if (res.DiscountAmount <= 0) continue;
                totalDiscount += res.DiscountAmount;
                applied.Add(new AppliedDiscountDto { RuleCode = r.Code, Description = string.Join("; ", res.Messages), Amount = res.DiscountAmount });
            }

            totalDiscount = Math.Round(totalDiscount, 2, MidpointRounding.ToEven);
            var total = Math.Round(subtotal - totalDiscount, 2, MidpointRounding.ToEven);
            return new PriceResultDto { SubTotal = subtotal, DiscountTotal = totalDiscount, Total = total, AppliedDiscounts = applied };
        }

        public Task<List<Product>> GetProductsAsync() => _productRepo.GetAllAsync();
    }
}
