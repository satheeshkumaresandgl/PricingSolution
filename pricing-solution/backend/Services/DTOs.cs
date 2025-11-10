
namespace PricingApi.Services.DTOs
{
    public record BasketItemDto(string sku, int quantity);
    public class PriceResultDto
    {
        public decimal SubTotal { get; init; }
        public decimal DiscountTotal { get; init; }
        public decimal Total { get; init; }
        public List<AppliedDiscountDto> AppliedDiscounts { get; init; } = new();
    }

    public class AppliedDiscountDto
    {
        public string RuleCode { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public decimal Amount { get; init; }
    }
}
