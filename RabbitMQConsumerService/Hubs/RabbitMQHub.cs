using Microsoft.AspNetCore.SignalR;

namespace ConsumerAPIProj.Hubs
{
    public class RabbitMQHub : Hub
    {
        //public async Task SendMessage(string user, string message)
        //{
        //    await Clients.All.SendAsync("ReceiveMessage", user, message);
        //}
    }
}