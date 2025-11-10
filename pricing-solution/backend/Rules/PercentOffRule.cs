
using PricingApi.Services.DTOs;

namespace PricingApi.Rules
{
    public class PercentOffRule : IDiscountRule
    {
        public string Code { get; }
        public string DisplayName { get; }
        public List<int> ProductIds { get; }
        public decimal Percentage { get; }
        public int Priority { get; }
        public bool IsActive { get; } = true;
        public int? MinQty { get; }

        public PercentOffRule(string code, string displayName, List<int> productIds, decimal percentage, int priority = 100, int? minQty = null)
        {
            Code = code;
            DisplayName = displayName;
            ProductIds = productIds;
            Percentage = percentage;
            Priority = priority;
            MinQty = minQty;
        }

        public DiscountApplicationResult Apply(Dictionary<int, BasketLine> basketLines)
        {
            var result = new DiscountApplicationResult();
            foreach (var pid in ProductIds)
            {
                if (!basketLines.TryGetValue(pid, out var line)) continue;
                if (MinQty.HasValue && line.Quantity < MinQty.Value) continue;
                var lineAmount = line.Product.Price * line.Quantity;
                var discount = Math.Round(lineAmount * (Percentage/100m), 2, MidpointRounding.ToEven);
                if (discount <= 0) continue;
                result.DiscountAmount += discount;
                result.Adjustments.Add(new DiscountAdjustment { ProductId = pid, FreeQuantity = 0, Amount = discount });
                result.Messages.Add($"{DisplayName}: {Percentage}% off on {line.Product.Name}");
            }
            result.DiscountAmount = Math.Round(result.DiscountAmount, 2, MidpointRounding.ToEven);
            return result;
        }
    }
}
