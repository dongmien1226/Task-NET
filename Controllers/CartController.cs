using ClothingStoreBackend.Data;
using ClothingStoreBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothingStoreBackend.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var cart = HttpContext.Session.Get<Dictionary<int, int>>("Cart") ?? new Dictionary<int, int>();
            var cartItems = new List<OrderItem>();
            decimal total = 0;

            foreach (var item in cart)
            {
                var product = await _context.Products.FindAsync(item.Key);
                if (product != null)
                {
                    cartItems.Add(new OrderItem
                    {
                        ProductId = product.Id,
                        Product = product,
                        Quantity = item.Value,
                        Price = product.Price // Snapshot price
                    });
                    total += product.Price * item.Value;
                }
            }

            ViewBag.Total = total;
            return View(cartItems);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var cart = HttpContext.Session.Get<Dictionary<int, int>>("Cart") ?? new Dictionary<int, int>();

            if (cart.ContainsKey(productId))
            {
                cart[productId]++;
            }
            else
            {
                cart[productId] = 1;
            }

            HttpContext.Session.Set("Cart", cart);
            TempData["SuccessMessage"] = "Item added to cart!";
            return RedirectToAction("Index", "Home"); // Or return to the previous page
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.Get<Dictionary<int, int>>("Cart");
            if (cart != null && cart.ContainsKey(productId))
            {
                cart.Remove(productId);
                HttpContext.Session.Set("Cart", cart);
            }
            return RedirectToAction("Index");
        }
    }
}