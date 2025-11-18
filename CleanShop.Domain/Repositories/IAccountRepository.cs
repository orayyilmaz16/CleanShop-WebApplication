using CleanShop.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CleanShop.Domain.Repositories
{
    public interface IAccountRepository
    {
        Task<IdentityResult> RegisterAsync(ApplicationUser user, string password);
        Task<SignInResult> LoginAsync(string email, string password);
        Task LogoutAsync();
    }
}
