using CleanShop.Domain.Entities;
using CleanShop.Domain.Repositories;
using Microsoft.AspNetCore.Identity;

namespace CleanShop.Application.Services
{
    public class AccountService
    {
        private readonly IAccountRepository _repo;
        private readonly UserManager<ApplicationUser> _userManager;


        public AccountService(IAccountRepository repo, UserManager<ApplicationUser> userManager)
        {
            _repo = repo;
            _userManager = userManager;
        }

        public async Task<IdentityResult> RegisterAsync(string fullName, string email, string password)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName
            };
            return await _repo.RegisterAsync(user, password);
        }

        public async Task<SignInResult> LoginAsync(string email, string password)
        {
            return await _repo.LoginAsync(email, password);
        }

        public async Task LogoutAsync()
        {
            await _repo.LogoutAsync();
        }

        public async Task<(bool Success, string? ErrorMessage)> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return (false, "No user found with this email.");
            }

            // Reset token üret
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Normalde burada email gönderilir. Biz örnek olarak console’a yazıyoruz:
            Console.WriteLine($"Password reset token for {email}: {token}");

            return (true, null);
        }

    }
}
