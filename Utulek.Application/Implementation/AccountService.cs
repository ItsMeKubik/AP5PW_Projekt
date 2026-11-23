using System;
using System.Threading.Tasks;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities.Interfaces;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Implementation
{
    public class AccountService : IAccountService
    {
        private readonly IAccountManager _accountManager;

        internal class UserRecord : IUser<int>
        {
            public int Id { get; set; }
            public string? UserName { get; set; }
            public DateTime? BirthDate { get; set; }
            public string? Email { get; set; }
            public string? PhoneNumber { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public double Money { get; set; }
        }

        public AccountService(IAccountManager accountManager)
        {
            _accountManager = accountManager;
        }

        public async Task<bool> RegisterAsync(string userName, string email, string password, string firstName, string lastName, string phone, DateTime? birthDate)
        {
            var userRecord = new UserRecord
            {
                Id = 0,
                UserName = userName,
                BirthDate = birthDate,
                Email = email,
                PhoneNumber = phone,
                FirstName = firstName,
                LastName = lastName
            };

            return await _accountManager.RegisterAsync(userRecord, password);
        }

        public async Task<bool> LoginAsync(string email, string password)
        {
            return await _accountManager.LoginAsync(email, password);
        }

        public async Task LogoutAsync()
        {
            await _accountManager.LogoutAsync();
        }

        public async Task<IUser<int>?> GetUserByUserNameAsync(string userName)
        {
            return await _accountManager.GetUserByUserNameAsync(userName);
        }

        public async Task<bool> IsLockedOutByEmailAsync(string email)
        {
            return await _accountManager.IsLockedOutByEmailAsync(email);
        }

        public async Task<bool> UserNameExistsAsync(string userName)
        {
            return await _accountManager.UserNameExistsAsync(userName);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _accountManager.EmailExistsAsync(email);
        }

        public async Task<bool> ChangeUserMoneyAsync(int userId, double delta)
        {
            return await _accountManager.ChangeUserMoneyAsync(userId, delta);
        }

        public async Task<(bool Succeeded, string? Error)> DeleteOwnAccountAsync(int userId)
        {
            return await _accountManager.DeleteOwnAccountAsync(userId);
        }
    }
}