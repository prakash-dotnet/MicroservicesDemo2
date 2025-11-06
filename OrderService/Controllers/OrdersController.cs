using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Services;

namespace OrderService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly ProductServiceClient _productService;

        public OrdersController(ProductServiceClient productService)
        {
            _productService = productService;
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> CreateOrder(int productId)
        {
            var product = await _productService.GetProductAsync(productId);
            if (product == null) return NotFound("Product not found.");

            var order = new
            {
                OrderId = Guid.NewGuid(),
                Product = product.Name,
                TotalAmount = product.Price,
                Status = "Order Created"
            };

            return Ok(order);
        }
    }
}
