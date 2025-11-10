
using Microsoft.AspNetCore.Mvc;
using PricingApi.Services;
using PricingApi.Services.DTOs;

namespace PricingApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PricingController : ControllerBase
    {
        private readonly IPricingService _pricing;
        public PricingController(IPricingService pricing) { _pricing = pricing; }

        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] BasketRequest req)
        {
            if (req?.Items == null || !req.Items.Any()) return BadRequest("Items required");
            try
            {
                var result = await _pricing.CalculateAsync(req.Items);
                return Ok(result);
            }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("products")]
        public async Task<IActionResult> Products() => Ok(await _pricing.GetProductsAsync());
    }

    public class BasketRequest
    {
        public List<BasketItemDto> Items { get; set; } = new();
    }
}
