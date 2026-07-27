using Microsoft.AspNetCore.Mvc;
using RabbitMQDemo.Services;
namespace RabbitMQDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestRabbitController : ControllerBase
    {
        private readonly IRabbitMQProducer _producer;

        public TestRabbitController(IRabbitMQProducer producer)
        {
            _producer = producer;
        }

        [HttpPost("send-message")]
        public async Task<IActionResult> SendTestMessage([FromBody] string content)
        {
            var testOrder = new 
            { 
                OrderId = Guid.NewGuid(), 
                Content = content, 
                CreatedAt = DateTime.Now 
            };
            
            await _producer.SendMessageAsync(testOrder, "orders_queue");

            return Ok(new { Message = "Đã ném tin nhắn vào RabbitMQ thành công!", Data = testOrder });
        }
    }
}