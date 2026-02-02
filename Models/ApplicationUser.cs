using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClothingStoreBackend.Models
{
    public class ApplicationUser : IdentityUser 
    {
        public string? AvatarUrl { get; set; }
    }
}
