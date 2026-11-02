using System.Threading.Tasks;
using Utulek.Domain.Entities.Interfaces;

namespace Utulek.Domain.Entities.Interfaces.Repository
{
    public interface IAccountManager
    {
        Task<bool> RegisterAsync(IUser<int> user, string password);
        Task<bool> LoginAsync(string email, string password);
        Task LogoutAsync();
    }
}