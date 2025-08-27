using System.Text;
using Newtonsoft.Json;
using RabbitMQ.Client;
using OrderService.Models;

namespace OrderService.Services
{
    public class RabbitMQSenderService
    {
        private readonly ConnectionFactory _factory;

        public RabbitMQSenderService()
        {
            _factory = new ConnectionFactory() { HostName = "localhost" };
        }

        public async Task SendMessageAsync(string message)
        {
            using var connection = await _factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(exchange: "logs", type: ExchangeType.Fanout);

            var body = Encoding.UTF8.GetBytes(message);
            await channel.BasicPublishAsync(exchange: "logs", routingKey: string.Empty, body: body);
        }

        public async Task SendOrderAsync(Order order)
        {
            var message = JsonConvert.SerializeObject(order);
            await SendMessageAsync(message);
        }
    }
}
