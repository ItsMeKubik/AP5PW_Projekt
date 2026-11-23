using Microsoft.AspNetCore.Identity;
using System.Linq;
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
                return false;

            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: false);
            return result.Succeeded;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<IUser<int>?> GetUserByUserNameAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName);
        }

        public async Task<bool> IsLockedOutByEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null && await _userManager.IsLockedOutAsync(user);
        }

        public async Task<bool> UserNameExistsAsync(string userName)
        {
            return await _userManager.FindByNameAsync(userName) != null;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) != null;
        }

        public async Task<bool> ChangeUserMoneyAsync(int userId, double delta)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return false;

            user.Money += delta;
            var result = await _userManager.UpdateAsync(user);
            return result.Succeeded;
        }

        public async Task<(bool Succeeded, string? Error)> DeleteOwnAccountAsync(int userId)
        {
            var person = await _userManager.FindByIdAsync(userId.ToString());
            if (person == null)
                return (false, "Uživatel nebyl nalezen.");

            if (await _userManager.IsInRoleAsync(person, "Admin"))
            {
                var admins = await _userManager.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                    return (false, "Poslední administrátor nemůže odstranit svůj účet.");
            }

            var result = await _userManager.DeleteAsync(person);
            if (!result.Succeeded)
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)));

            await _signInManager.SignOutAsync();
            return (true, null);
        }
    }
}