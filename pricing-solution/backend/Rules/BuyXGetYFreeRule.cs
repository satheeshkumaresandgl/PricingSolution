
using PricingApi.Services.DTOs;

namespace PricingApi.Rules
{
    public class BuyXGetYFreeRule : IDiscountRule
    {
        public string Code { get; }
        public string DisplayName { get; }
        public int TargetProductId { get; }
        public int X { get; }
        public int Y { get; }
        public int Priority { get; }
        public bool IsActive { get; } = true;

        public BuyXGetYFreeRule(string code, string displayName, int productId, int x, int y, int priority = 100)
        {
            Code = code;
            DisplayName = displayName;
            TargetProductId = productId;
            X = x;
            Y = y;
            Priority = priority;
        }

        public DiscountApplicationResult Apply(Dictionary<int, BasketLine> basketLines)
        {
            var result = new DiscountApplicationResult();
            if (!basketLines.TryGetValue(TargetProductId, out var line)) return result;
            var q = line.Quantity;
            if (q <= X) return result;
            var groupSize = X + Y;
            var freeGroups = q / groupSize;
            var freeUnits = freeGroups * Y;
            if (freeUnits <= 0) return result;
            var discount = freeUnits * line.Product.Price;
            result.DiscountAmount = Math.Round(discount, 2, MidpointRounding.ToEven);
            result.Adjustments.Add(new DiscountAdjustment { ProductId = TargetProductId, FreeQuantity = freeUnits, Amount = result.DiscountAmount });
            result.Messages.Add($"{DisplayName}: {freeUnits} free units");
            return result;
        }
    }
}
