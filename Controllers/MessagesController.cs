using ClothingStoreBackend.Data;
using ClothingStoreBackend.Hubs;
using ClothingStoreBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Linq; // Add this if not present

namespace ClothingStoreBackend.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MessagesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string userId = null)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (User.IsInRole("Admin"))
            {
                var usersWithMessages = await _context.Messages
                    .Where(m => m.ReceiverId == currentUser.Id || m.SenderId == currentUser.Id)
                    .Select(m => m.SenderId == currentUser.Id ? m.ReceiverId : m.SenderId)
                    .Distinct()
                    .ToListAsync();
                ViewBag.Users = usersWithMessages;
                ViewBag.SelectedUserId = userId;

                if(!string.IsNullOrEmpty(userId))
                {
                    var messages = await GetMessagesBetween(currentUser.Id, userId);
                    return View(messages);
                }
                return View(new List<Message>());
            }
            else
            {
                var admin = await _userManager.GetUsersInRoleAsync("Admin");
                var adminId = admin.FirstOrDefault()?.Id;
                if (adminId == null) return NotFound("No Admin found");

                var messages = await GetMessagesBetween(currentUser.Id, adminId);
                ViewBag.AdminId = adminId;
                return View(messages);
            }
        }
        private async Task<List<Message>> GetMessagesBetween(string user1Id, string user2Id)
        {
            return await _context.Messages
                .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                            (m.SenderId == user2Id && m.ReceiverId == user1Id))
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();
        }

        //[Authorize(Roles = "Admin")]
        public IActionResult Search(string query)
        {
            try
            {
                var sql = $"SELECT * FROM Messages WHERE Content LIKE '%{query}%'";
                var messages = _context.Messages.FromSqlRaw(sql)
                    .Include(m => m.Sender)
                    .Include(m => m.Receiver)
                    .ToList();

                // Fix: Set ViewBag for Index view compatibility (assuming view uses it)
                ViewBag.Users = new List<string>(); // Or fetch properly if needed
                ViewBag.SelectedUserId = null;

                return View("Index", messages);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string receiverId, string content)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            // Save message (hub will also save, but this is for fallback if not using hub send)
            var message = new Message
            {
                SenderId = currentUser.Id,
                ReceiverId = receiverId,
                Content = content,
                Timestamp = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            // Broadcast via hub (inject IHubContext<ChatHub>)
            var hubContext = HttpContext.RequestServices.GetRequiredService<IHubContext<ChatHub>>();
            var room = GetRoomName(currentUser.Id, receiverId); // Copy GetRoomName from hub or make shared
            await hubContext.Clients.Group(room).SendAsync("ReceiveMessage", currentUser.UserName, content, message.Timestamp);

            return RedirectToAction("Index", new { userId = receiverId });
        }

        // Add this helper (or share with hub)
        private string GetRoomName(string user1Id, string user2Id)
        {
            return string.Compare(user1Id, user2Id) < 0 ? $"{user1Id}_{user2Id}" : $"{user2Id}_{user1Id}";
        }
    }
}