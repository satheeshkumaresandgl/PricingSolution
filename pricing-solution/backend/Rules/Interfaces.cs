
using PricingApi.Models;
using PricingApi.Services.DTOs;

namespace PricingApi.Rules
{
    public interface IDiscountRule
    {
        string Code { get; }
        string DisplayName { get; }
        int Priority { get; }
        bool IsActive { get; }
        DiscountApplicationResult Apply(Dictionary<int, BasketLine> basketLines);
    }

    public class DiscountApplicationResult
    {
        public decimal DiscountAmount { get; set; } = 0m;
        public List<DiscountAdjustment> Adjustments { get; set; } = new();
        public List<string> Messages { get; set; } = new();
    }

    public class DiscountAdjustment
    {
        public int ProductId { get; set; }
        public int FreeQuantity { get; set; }
        public decimal Amount { get; set; }
    }

    public class BasketLine
    {
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
    }
}
