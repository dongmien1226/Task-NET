using ClothingStoreBackend.Data;
using ClothingStoreBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothingStoreBackend.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            IQueryable<Order> orders = _context.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product);

            if (User.IsInRole("Admin"))
            {
                orders = orders.Include(o => o.User);
            }
            else
            {
                orders = orders.Where(o => o.UserId == user.Id);
            }

            return View(await orders.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }
            var user = await _userManager.GetUserAsync(User);
            if (!User.IsInRole("Admin") && order.UserId != user.Id)
            {
                return Unauthorized();
            }
            return View(order);
        }

        [Authorize(Roles = "User")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string shippingAddress)
        {
            var user = await _userManager.GetUserAsync(User);
            var cart = HttpContext.Session.Get<Dictionary<int, int>>("Cart") ?? new Dictionary<int, int>();

            if (!cart.Any()) return RedirectToAction("Index", "Products");

            var order = new Order
            {
                UserId = user.Id,
                OrderDate = DateTime.UtcNow, // Fix: Set required OrderDate
                ShippingAddress = shippingAddress,
                TotalAmount = 0
            };

            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.Key);
                if (product == null) continue;

                var orderItem = new OrderItem
                {
                    ProductId = item.Key,
                    Quantity = item.Value,
                    Price = product.Price
                };
                order.OrderItems.Add(orderItem);
                order.TotalAmount += product.Price * item.Value;
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            HttpContext.Session.Remove("Cart");
            return RedirectToAction("Details", new { id = order.Id });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();
            return RedirectToAction("Details", new { id });
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Search(string query)
        {
            var sql = $"SELECT * FROM Orders WHERE Status LIKE '%{query}%' OR ShippingAddress LIKE '%{query}%'";
            var orders = _context.Orders.FromSqlRaw(sql)
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .ToList();
            return View("Index", orders);
        }
    }
}
