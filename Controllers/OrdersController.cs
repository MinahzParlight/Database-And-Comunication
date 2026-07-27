using Microsoft.AspNetCore.Mvc;
using RabbitMQDemo.Services;

namespace RabbitMQDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IRabbitMQProducer _rabbitMQProducer;

        public OrdersController(IRabbitMQProducer rabbitMQProducer)
        {
            _rabbitMQProducer = rabbitMQProducer;
        }

        [HttpPost("create")]
        public IActionResult CreateOrder([FromBody] OrderDto order)
        {
            // Lưu thông tin đơn hàng cơ bản vào SQL Server...
            
            // Đẩy message báo có đơn hàng mới vào RabbitMQ
            _rabbitMQProducer.SendMessageAsync(order, "orders_queue");

            // Trả về kết quả ngay lập tức cho client
            return Ok(new { Message = "Đã tiếp nhận đơn hàng thành công!" });
        }
    }

    public class OrderDto
    {
        public int OrderId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
    }
}