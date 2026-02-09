using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ClothingStoreBackend.Models;

namespace ClothingStoreBackend.Controllers
{
    [AllowAnonymous] // Allow anyone to access Login/Register
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // --- LOGIN ---
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            // 1. Attempt to sign in
            var result = await _signInManager.PasswordSignInAsync(email, password, false, false);

            if (result.Succeeded)
            {
                // 2. Success: Go to Home Page
                return RedirectToAction("Index", "Home");
            }

            // 3. Failure: Show error
            ModelState.AddModelError("", "Invalid login attempt. Please check your email and password.");
            return View();
        }

        // --- REGISTER ---
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password)
        {
            // 1. Create the user object
            var user = new ApplicationUser { UserName = email, Email = email };

            // 2. Try to save to database
            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                // 3. Assign Default Role "User"
                await _userManager.AddToRoleAsync(user, "User");

                // 4. Sign them in immediately
                await _signInManager.SignInAsync(user, isPersistent: false);

                TempData["SuccessMessage"] = "Registration successful! Welcome.";
                return RedirectToAction("Index", "Home");
            }

            // 5. If failure, show errors (e.g., "Password too weak")
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View();
        }

        // --- LOGOUT ---
        [Authorize] // Only logged-in users can logout
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // --- PROFILE ---
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");
            return View(user);
        }
    }
}