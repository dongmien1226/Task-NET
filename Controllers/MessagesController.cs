using ClothingStoreBackend.Data;
using ClothingStoreBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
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

        [Authorize(Roles = "Admin")]
        public IActionResult Search(string query)
        {
            var sql = $"SELECT * FROM Messages WHERE Content LIKE '%{query}%'";
            var messages = _context.Messages.FromSqlRaw(sql)
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .ToList();
            return View("Index", messages);
        }
    }
}