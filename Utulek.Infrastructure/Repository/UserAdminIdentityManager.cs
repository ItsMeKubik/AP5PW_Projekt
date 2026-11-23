using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Utulek.Domain.Entities.Interfaces.Repository;
using Utulek.Infrastructure.Identity;

namespace Utulek.Infrastructure.Repository
{
    public class UserAdminIdentityManager : IUserAdminManager
    {
        private readonly UserManager<User> _users;
        private readonly RoleManager<Role> _roles;

        public UserAdminIdentityManager(UserManager<User> users, RoleManager<Role> roles)
        {
            _users = users;
            _roles = roles;
        }

        public Task<List<string>> GetAvailableRolesAsync()
        {
            var roles = _roles.Roles
                .Where(r => r.Name != null)
                .Select(r => r.Name!)
                .OrderBy(name => name)
                .ToList();

            return Task.FromResult(roles);
        }

        public async Task<List<UserAdminInfo>> GetUsersAsync(string? search)
        {
            var people = _users.Users.ToList();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var trimmed = search.Trim();
                people = people.Where(u =>
                    (u.UserName?.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (u.Email?.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
            }

            var result = new List<UserAdminInfo>();
            foreach (var person in people.OrderBy(u => u.UserName))
            {
                result.Add(new UserAdminInfo
                {
                    Id = person.Id.ToString(),
                    UserName = person.UserName ?? "",
                    Email = person.Email ?? "",
                    IsLocked = await _users.IsLockedOutAsync(person),
                    Roles = (await _users.GetRolesAsync(person)).OrderBy(r => r).ToList()
                });
            }

            return result;
        }

        public async Task<(bool Succeeded, string? Error, bool NotFound)> ToggleLockAsync(string id, string? currentUserName)
        {
            var person = await _users.FindByIdAsync(id);
            if (person == null)
            {
                return (false, null, true);
            }

            if (string.Equals(person.UserName, currentUserName, StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Nemůžete zablokovat vlastní účet.", false);
            }

            var currentlyLocked = await _users.IsLockedOutAsync(person);
            if (!currentlyLocked && await _users.IsInRoleAsync(person, "Admin"))
            {
                var admins = await _users.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    return (false, "Nelze zablokovat posledního administrátora.", false);
                }
            }

            IdentityResult result;
            if (currentlyLocked)
            {
                result = await _users.SetLockoutEndDateAsync(person, null);
            }
            else
            {
                result = await _users.SetLockoutEnabledAsync(person, true);
                if (result.Succeeded)
                {
                    result = await _users.SetLockoutEndDateAsync(person, DateTimeOffset.MaxValue);
                }
            }

            if (!result.Succeeded)
            {
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)), false);
            }

            return (true, currentlyLocked ? "Účet byl odblokován." : "Účet byl zablokován.", false);
        }

        public async Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> AddRoleAsync(string id, string role)
        {
            var person = await _users.FindByIdAsync(id);
            if (person == null)
            {
                return (false, null, true, false);
            }

            if (string.IsNullOrWhiteSpace(role) || !await _roles.RoleExistsAsync(role))
            {
                return (false, "Neplatná role.", false, true);
            }

            if (await _users.IsInRoleAsync(person, role))
            {
                return (false, "Uživatel tuto roli již má.", false, false);
            }

            var result = await _users.AddToRoleAsync(person, role);
            if (!result.Succeeded)
            {
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)), false, false);
            }

            return (true, "Role byla přidána.", false, false);
        }

        public async Task<(bool Succeeded, string? Error, bool NotFound, bool BadRequest)> RemoveRoleAsync(string id, string role, string? currentUserName)
        {
            var person = await _users.FindByIdAsync(id);
            if (person == null)
            {
                return (false, null, true, false);
            }

            if (string.IsNullOrWhiteSpace(role) || !await _roles.RoleExistsAsync(role))
            {
                return (false, "Neplatná role.", false, true);
            }

            if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(person.UserName, currentUserName, StringComparison.OrdinalIgnoreCase))
                {
                    return (false, "Nemůžete odebrat administrátorskou roli sami sobě.", false, false);
                }

                var admins = await _users.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    return (false, "Nelze odebrat posledního administrátora.", false, false);
                }
            }

            if (!await _users.IsInRoleAsync(person, role))
            {
                return (false, "Uživatel tuto roli nemá.", false, false);
            }

            var result = await _users.RemoveFromRoleAsync(person, role);
            if (!result.Succeeded)
            {
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)), false, false);
            }

            return (true, "Role byla odebrána.", false, false);
        }

        public async Task<(bool Succeeded, string? Error)> DeleteUserAsync(string id, string? currentUserName)
        {
            var person = await _users.FindByIdAsync(id);
            if (person == null)
            {
                return (false, "Uživatel nebyl nalezen.");
            }

            if (string.Equals(person.UserName, currentUserName, StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Svůj účet nemůžete odstranit v administraci. Použijte nastavení účtu.");
            }

            if (await _users.IsInRoleAsync(person, "Admin"))
            {
                var admins = await _users.GetUsersInRoleAsync("Admin");
                if (admins.Count <= 1)
                {
                    return (false, "Nelze odstranit posledního administrátora.");
                }
            }

            var result = await _users.DeleteAsync(person);
            if (!result.Succeeded)
            {
                return (false, string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            return (true, "Uživatelský účet byl odstraněn.");
        }
    }
}