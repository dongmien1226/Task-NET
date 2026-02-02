using Microsoft.AspNetCore.Mvc;

namespace ClothingStoreBackend.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
