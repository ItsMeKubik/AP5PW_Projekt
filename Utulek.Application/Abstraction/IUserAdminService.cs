using System.Collections.Generic;
using System.Threading.Tasks;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Abstraction
{
    public interface IUserAdminService
    {
        Task<List<string>> GetAvailableRolesAsync();
        Task<List<UserAdminInfo>> GetUsersAsync(string? search);
        Task<(bool Succeeded, string? Error, bool NotFound)> ToggleLockAsync(string id, string? currentUserName);
        Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> AddRoleAsync(string id, string role);
        Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> RemoveRoleAsync(string id, string role, string? currentUserName);
        Task<(bool Succeeded, string? Error)> DeleteUserAsync(string id, string? currentUserName);
    }
}