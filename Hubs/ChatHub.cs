using Microsoft.AspNetCore.SignalR;
using ClothingStoreBackend.Models;
using ClothingStoreBackend.Data;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace ClothingStoreBackend.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatHub(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Clients join a "room" based on the conversation (sorted user IDs for uniqueness)
        public async Task JoinChat(string otherUserId)
        {
            var currentUserId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var room = GetRoomName(currentUserId, otherUserId);
            await Groups.AddToGroupAsync(Context.ConnectionId, room);
        }

        // Send message (called from JS or controller)
        public async Task SendMessage(string receiverId, string content)
        {
            var senderId = Context.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var sender = await _userManager.FindByIdAsync(senderId);
            var receiver = await _userManager.FindByIdAsync(receiverId);

            if (sender == null || receiver == null) return;

            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content,
                Timestamp = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            var room = GetRoomName(senderId, receiverId);

            // Broadcast to the room
            await Clients.Group(room).SendAsync("ReceiveMessage", sender.UserName, message.Content, message.Timestamp);
        }

        private string GetRoomName(string user1Id, string user2Id)
        {
            // Sort IDs for consistent room name
            return string.Compare(user1Id, user2Id) < 0 ? $"{user1Id}_{user2Id}" : $"{user2Id}_{user1Id}";
        }
    }
}