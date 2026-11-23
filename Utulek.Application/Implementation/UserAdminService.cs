using System.Collections.Generic;
using System.Threading.Tasks;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities.Interfaces.Repository;

namespace Utulek.Application.Implementation
{
    public class UserAdminService : IUserAdminService
    {
        private readonly IUserAdminManager _userAdminManager;

        public UserAdminService(IUserAdminManager userAdminManager)
        {
            _userAdminManager = userAdminManager;
        }

        public async Task<List<string>> GetAvailableRolesAsync()
        {
            return await _userAdminManager.GetAvailableRolesAsync();
        }

        public async Task<List<UserAdminInfo>> GetUsersAsync(string? search)
        {
            return await _userAdminManager.GetUsersAsync(search);
        }

        public async Task<(bool Succeeded, string? Error, bool NotFound)> ToggleLockAsync(string id, string? currentUserName)
        {
            return await _userAdminManager.ToggleLockAsync(id, currentUserName);
        }

        public async Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> AddRoleAsync(string id, string role)
        {
            return await _userAdminManager.AddRoleAsync(id, role);
        }

        public async Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> RemoveRoleAsync(string id, string role, string? currentUserName)
        {
            return await _userAdminManager.RemoveRoleAsync(id, role, currentUserName);
        }

        public async Task<(bool Succeeded, string? Error)> DeleteUserAsync(string id, string? currentUserName)
        {
            return await _userAdminManager.DeleteUserAsync(id, currentUserName);
        }
    }
}