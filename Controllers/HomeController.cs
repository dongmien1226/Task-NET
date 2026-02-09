using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ClothingStoreBackend.Models;
using ClothingStoreBackend.Data; // Để ApplicationDbContext
using Microsoft.EntityFrameworkCore; // Để ToListAsync

namespace ClothingStoreBackend.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Fetch some products (top 6 mới nhất)
            var products = await _context.Products
                .OrderByDescending(p => p.Id) // Mới nhất trên cùng
                .Take(6) // Chỉ lấy 6
                .ToListAsync();

            return View(products); // Pass list đến View
        }

        // Các action khác giữ nguyên
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}