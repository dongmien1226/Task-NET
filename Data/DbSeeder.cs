using ClothingStoreBackend.Models;
using Microsoft.AspNetCore.Identity;

namespace ClothingStoreBackend.Data
{
    public static class DbSeeder
    {
        // Renamed from SeedAdminAsync to SeedUsersAsync
        public static async Task SeedUsersAsync(IServiceProvider serviceProvider)
        {
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // 1. Ensure Roles Exist (Admin & User)
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. Seed Admin User
            var adminEmail = "admin@store.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(newAdmin, "Admin123!");

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }

            // 3. Seed Normal User (New Logic)
            var userEmail = "user@store.com";
            var normalUser = await userManager.FindByEmailAsync(userEmail);

            if (normalUser == null)
            {
                var newUser = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    EmailConfirmed = true
                };

                // Create user with password
                var result = await userManager.CreateAsync(newUser, "User123!");

                if (result.Succeeded)
                {
                    // Assign the "User" role
                    await userManager.AddToRoleAsync(newUser, "User");
                }
            }
        }

        public static async Task SeedProductsAsync(ApplicationDbContext context)
        {
            if (!context.Products.Any())
            {
                var products = new List<Product>();
                for (int i = 1; i <= 1000; i++)
                {
                    products.Add(new Product
                    {
                        Name = $"Cookie {i}",
                        Description = $"Freshly baked delicious Cookie {i}",
                        Price = 10 + (decimal)(i * 0.01),
                        ImageUrl = "/images/cookie.jpg"
                    });
                }

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
            }
        }
    }
}