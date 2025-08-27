using System.Text;
using ConsumerAPIProj.Hubs;
using Microsoft.AspNetCore.SignalR;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace ConsumerAPIProj.Services
{
    public class RabbitMQBackgroundConsumer : BackgroundService
    {
        private readonly IHubContext<RabbitMQHub> _hubContext;

        public RabbitMQBackgroundConsumer(IHubContext<RabbitMQHub> hubContext)
        {
            _hubContext = hubContext ?? throw new ArgumentNullException(nameof(hubContext));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory
            {
                HostName = "localhost",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.ExchangeDeclareAsync(exchange: "logs", type: ExchangeType.Fanout);
            QueueDeclareOk queueDeclareResult = await channel.QueueDeclareAsync(queue: "test-queue-ui");
            var queueName = queueDeclareResult.QueueName;
            // Bind the queue to the exchange
            await channel.QueueBindAsync(queue: queueName, exchange: "logs", routingKey: string.Empty);

            Console.WriteLine(" [*] Waiting for logs...");

            var consumer = new AsyncEventingBasicConsumer(channel);
            consumer.ReceivedAsync += async (model, ea) =>
            {
                byte[] body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($" [x] Received: {message}");
                // send the message to all connected clients via SignalR
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", message);
                Console.WriteLine("debugzz");
            };
            await channel.BasicConsumeAsync(queue: queueName, autoAck: true, consumer: consumer);
            // to stay waiting for messages and don't exit the service immediately
            while (!stoppingToken.IsCancellationRequested)
            {
                // to keep the service alive
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}


//namespace reciever
//{
//    internal class Receive
//    {
//        private readonly IHubContext<reciever.Hubs.Hubs> _hubContext;

//        public Receive(IHubContext<reciever.Hubs.Hubs> hubContext)
//        {
//            _hubContext = hubContext ?? throw new ArgumentNullException(nameof(hubContext));
//        }

//        public async Task StartReceiving()
//        {
//            var factory = new ConnectionFactory
//            {
//                HostName = "localhost",
//                Port = 5672,
//                UserName = "guest",
//                Password = "guest"
//            };
//            using var connection = await factory.CreateConnectionAsync();
//            using var channel = await connection.CreateChannelAsync();

//            await channel.ExchangeDeclareAsync(exchange: "logs", type: ExchangeType.Fanout);
//            await channel.QueueDeclareAsync(queue: "orderFeed", durable: false, exclusive: false, autoDelete: false, arguments: null);
//            await channel.QueueBindAsync(queue: "orderFeed", exchange: "logs", routingKey: "");

//            var consumer = new AsyncEventingBasicConsumer(channel);
//            consumer.ReceivedAsync += (model, ea) =>
//            {
//                var body = ea.Body.ToArray();
//                var message = Encoding.UTF8.GetString(body);
//                _hubContext.Clients.All.SendAsync("ReceiveOrder", message);
//                Console.WriteLine($" [x] Received {message}");
//                return Task.CompletedTask;
//            };

//            await channel.BasicConsumeAsync(queue: "orderFeed", autoAck: true, consumer: consumer);
//            Console.WriteLine("Waiting for messages. Press [enter] to exit.");
//            Console.ReadLine();
//        }
//    }
//}