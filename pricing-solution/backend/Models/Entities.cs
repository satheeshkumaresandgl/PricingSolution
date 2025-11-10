
namespace PricingApi.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Sku { get; set; } = null!;
        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class DiscountRule
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
        public string RuleType { get; set; } = null!;
        public string Parameters { get; set; } = "{}";
        public bool IsActive { get; set; } = true;
        public int Priority { get; set; } = 100;
        public List<DiscountRuleProduct> Products { get; set; } = new();
    }

    public class DiscountRuleProduct
    {
        public int DiscountRuleId { get; set; }
        public DiscountRule DiscountRule { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
