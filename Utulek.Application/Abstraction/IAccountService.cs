using System;
using System.Threading.Tasks;

namespace Utulek.Application.Abstraction
{
    public interface IAccountService
    {
        Task<bool> RegisterAsync(string userName, string email, string password, string firstName, string lastName, string phone, DateTime? birthDate);
        Task<bool> LoginAsync(string email, string password);
        Task LogoutAsync();
    }
}