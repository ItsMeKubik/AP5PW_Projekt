using System.Collections.Generic;
using System.Threading.Tasks;

namespace Utulek.Domain.Entities.Interfaces.Repository
{
    public class UserAdminInfo
    {
        public string Id { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsLocked { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public interface IUserAdminManager
    {
        Task<List<string>> GetAvailableRolesAsync();
        Task<List<UserAdminInfo>> GetUsersAsync(string? search);
        Task<(bool Succeeded, string? Error, bool NotFound)> ToggleLockAsync(string id, string? currentUserName);
        Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> AddRoleAsync(string id, string role);
        Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> RemoveRoleAsync(string id, string role, string? currentUserName);
        Task<(bool Succeeded, string? Error)> DeleteUserAsync(string id, string? currentUserName);
    }
}