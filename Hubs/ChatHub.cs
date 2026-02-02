using ClothingStoreBackend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ClothingStoreBackend.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;
        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        // send message
        public async Task SendMessage(string receiverId, string context)
        {
            var senderId = Context.UserIdentifier; // user id from authentication
            if (string.IsNullOrEmpty(senderId)) return;

            var message = new Models.Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = context,
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            await Clients.User(receiverId).SendAsync("ReceiveMessage", new
            {
                message.Id,
                message.SenderId,
                message.ReceiverId,
                message.Content,
            });
            await Clients.Caller.SendAsync("ReceiveMessage", new
            {
                message.Id,
                message.SenderId,
                message.ReceiverId,
                message.Content,
            });
        }
    }
}
