using System.Threading.Tasks;
using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Domain.Entities.Interfaces.Repository
{
    public interface IAccountManager
    {
        Task<bool> RegisterAsync(IUser<int> user, string password);
        Task<bool> LoginAsync(string email, string password);
        Task LogoutAsync();
        Task<IUser<int>?> GetUserByUserNameAsync(string userName);
        Task<bool> IsLockedOutByEmailAsync(string email);
        Task<bool> UserNameExistsAsync(string userName);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> ChangeUserMoneyAsync(int userId, double delta);
        Task<(bool Succeeded, string? Error)> DeleteOwnAccountAsync(int userId);
    }
}