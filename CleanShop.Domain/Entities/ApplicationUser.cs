using Microsoft.AspNetCore.Identity;

namespace CleanShop.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Ek alanlar
        public string FullName { get; set; } = string.Empty;
    }
}
