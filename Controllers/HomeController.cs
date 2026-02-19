using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using ClothingStoreBackend.Models;
using ClothingStoreBackend.Data; 
using Microsoft.EntityFrameworkCore; 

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
            var products = await _context.Products
                .OrderByDescending(p => p.Id) 
                .Take(6) 
                .ToListAsync();

            return View(products); 
        }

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