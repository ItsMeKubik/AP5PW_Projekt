using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Utulek.Domain.Entities.Interfaces;
using Utulek.Domain.Entities.Interfaces.Repository;
using Utulek.Infrastructure.Identity;

namespace Utulek.Infrastructure.Repository
{
    public class AccountIdentityManager : IAccountManager
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AccountIdentityManager(UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<bool> RegisterAsync(IUser<int> user, string password)
        {
            var newUser = new User
            {
                UserName = user.UserName,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                BirthDate = user.BirthDate
            };

            var result = await _userManager.CreateAsync(newUser, password);

            if (!result.Succeeded)
                return false;

            var roleResult = await _userManager.AddToRoleAsync(newUser, "Customer");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(newUser);
                return false;
            }
            return true;
        }
        public async Task<bool> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return false;
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: false);
            return result.Succeeded;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}