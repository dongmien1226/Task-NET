using ClothingStoreBackend.Data;
using ClothingStoreBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.IO; // Fix: For Path, Directory, FileStream, Guid

namespace ClothingStoreBackend.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductsController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _context.Products.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        [Authorize(Roles = "Admin")] // Fix: Add missing GET Create with auth
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Product product, IFormFile image)
        {
            if (ModelState.IsValid)
            {
                string imageUrl = "/images/default.jpg"; // Default if no image

                if (image != null && image.Length > 0)
                {
                    string uploadFolder = Path.Combine(_environment.WebRootPath, "images");

                    if (!Directory.Exists(uploadFolder))
                    {
                        Directory.CreateDirectory(uploadFolder);
                    }

                    string fileName = image.FileName;
                    string filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await image.CopyToAsync(stream);
                    }

                    imageUrl = "/images/" + fileName;
                }

                product.ImageUrl = imageUrl;

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile image)
        {
            if (id != product.Id) return NotFound();

            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct == null) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    existingProduct.Name = product.Name;
                    existingProduct.Description = product.Description;
                    existingProduct.Price = product.Price;

                    if (image != null && image.Length > 0)
                    {
                        string uploadFolder = Path.Combine(_environment.WebRootPath, "images");
                        if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                        string filePath = Path.Combine(uploadFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        existingProduct.ImageUrl = "/images/" + uniqueFileName;
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Search(string query)
        {
            var sql = $"SELECT * FROM Products WHERE Name LIKE '%{query}%'";
            var products = await _context.Products.FromSqlRaw(sql).ToListAsync();
            return View("Index", products);
        }

        [AllowAnonymous]
        public IActionResult ViewProductFile(int id, string filePath)
        {
            var product = _context.Products.Find(id);
            if (product == null) return NotFound();
            try
            {
                string content;
                if (filePath.StartsWith("http://") || filePath.StartsWith("https://"))
                {
                    using (var client = new HttpClient())
                    {
                        content = client.GetStringAsync(filePath).Result;
                    }
                } else
                {
                    content = System.IO.File.ReadAllText(filePath);
                }
                ViewBag.ProductFileContent = content;
                return View("Details", product);
            } 
            catch (Exception ex)
            {
                return Content("Error viewing file: " + ex.Message);
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ImportProductsXml(IFormFile xmlFile)
        {
            if (xmlFile == null) return BadRequest();

            using (var stream = xmlFile.OpenReadStream())
            {
                var doc = new System.Xml.XmlDocument();
                doc.Load(stream);
                var name = doc.SelectSingleNode("//product/name")?.InnerText;
                var product = new Product { Name = name };
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}