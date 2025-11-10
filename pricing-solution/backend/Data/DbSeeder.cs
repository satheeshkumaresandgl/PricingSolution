
using PricingApi.Data;
using PricingApi.Models;
using System.Text.Json;

namespace PricingApi.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext ctx)
        {
            if (!ctx.Products.Any())
            {
                ctx.Products.AddRange(
                    new Product{ Sku="APPLE", Name="Apple", Price=1.00m },
                    new Product{ Sku="ORANGE", Name="Orange", Price=0.80m },
                    new Product{ Sku="BANANA", Name="Banana", Price=0.50m }
                );
                ctx.SaveChanges();
            }

            if (!ctx.DiscountRules.Any())
            {
                var appleRule = new DiscountRule {
                    Code="B2G1_APPLE",
                    DisplayName="Buy 2 Get 1 Free - Apple",
                    RuleType="BUY_X_GET_Y",
                    Parameters = JsonSerializer.Serialize(new { x=2, y=1 }),
                    Priority = 10
                };
                ctx.DiscountRules.Add(appleRule);
                ctx.SaveChanges();

                var link = new DiscountRuleProduct {
                    DiscountRuleId = appleRule.Id,
                    ProductId = ctx.Products.First(p=>p.Sku=="APPLE").Id
                };
                ctx.DiscountRuleProducts.Add(link);

                var orangeRule = new DiscountRule {
                    Code="ORANGE_10P",
                    DisplayName="10% off Oranges if qty >=5",
                    RuleType="PERCENT_OFF",
                    Parameters = JsonSerializer.Serialize(new { percentage = 10, minQty = 5 }),
                    Priority = 20
                };
                ctx.DiscountRules.Add(orangeRule);
                ctx.SaveChanges();

                ctx.DiscountRuleProducts.Add(new DiscountRuleProduct {
                    DiscountRuleId = orangeRule.Id,
                    ProductId = ctx.Products.First(p=>p.Sku=="ORANGE").Id
                });

                ctx.SaveChanges();
            }
        }
    }
}
