using Microsoft.AspNetCore.Mvc;

namespace RabbitMQDemo.Api
{
    [ApiController] 
    [Route("api/[controller]")] 
    public class ProductApiController : ControllerBase
    {
        // GET: /api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = new List<object>
            {
                new { Id = 1, Name = "Cà phê đen", Price = 25000 },
                new { Id = 2, Name = "Cà phê sữa", Price = 30000 }
            };

            return Ok(products); 
        }

        // POST: /api/products
        [HttpPost]
        public IActionResult Create([FromBody] ProductDto input)
        {
            // Xử lý lưu database tại đây...
            return CreatedAtAction(nameof(GetAll), new { id = 1 }, input);
        }
    }

    public class ProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}