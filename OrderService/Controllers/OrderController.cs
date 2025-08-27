using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        // declaring replaced built-in logger (serilog) to track all what's happening in this controller
        private readonly ILogger<OrderController> _logger;
        private readonly AppDbContext _context;
        private readonly RabbitMQSenderService _mqSender;
        public OrderController(ILogger<OrderController> logger, AppDbContext context, RabbitMQSenderService mqSender)
        {
            _logger = logger;
            _context = context;
            _mqSender = mqSender;
        }
        [HttpPost("submit")]
        public async Task<ActionResult<Order>> SubmitOrder([FromBody] Order order)
        {
            if (order == null || string.IsNullOrWhiteSpace(order.ProductName) || order.Price <= 0)
            {
                return BadRequest("Invalid order data.");
            }
            // Save to DB
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            // Send message to RabbitMQ Queue
            await _mqSender.SendMessageAsync($"Order submitted: {JsonConvert.SerializeObject(order)}");
            return CreatedAtAction(nameof(SubmitOrder), new { id = order.Id }, order);
        }
        [HttpGet("OrdersList")]
        public ActionResult<IEnumerable<Order>> GetAllOrders()
        {
            return Ok(_context.Orders);
        }
    }
}
