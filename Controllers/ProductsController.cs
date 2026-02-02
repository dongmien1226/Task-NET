using ClothingStoreBackend.Data;
using ClothingStoreBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClothingStoreBackend.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }
        [AllowAnonymous]
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create() => View();

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(Product product, IFormFile image)
        {
            if(image != null)
            {
                var filePath = Path.Combine("wwwroot/images", image.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create)) 
                {
                    await image.CopyToAsync(stream);
                }
                product.ImageUrl = "/images/" + image.FileName;
            }
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(Product product, IFormFile? image)
        {
            if(image != null)
            {
                var filePath = Path.Combine("wwwroot/images", image.FileName);
                using (var stream = new FileStream(filePath, FileMode.Create)) 
                {
                    await image.CopyToAsync(stream);
                }
                product.ImageUrl = "/images/" + image.FileName;
            }
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        public IActionResult Search(string query)
        {
            if (string.IsNullOrEmpty(query)) return View(new List<Product>());

            var sql = $"SELECT * FROM Products WHERE Name LIKE '%{query}%'";
            var products = _context.Products.FromSqlRaw(sql).ToList();
            return View(products);
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            var cart = HttpContext.Session.Get<Dictionary<int, int>>("Cart") ?? new Dictionary<int, int>();
            if (cart.ContainsKey(productId)) cart[productId] += quantity;
            else cart[productId] = quantity;
            HttpContext.Session.Set("Cart", cart);
            return RedirectToAction("Index");
        }
    }
}
