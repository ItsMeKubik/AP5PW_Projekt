using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Utulek.Web.Models;
using AppUser = Utulek.Infrastructure.Identity.User;
using AppRole = Utulek.Infrastructure.Role;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;

namespace Utulek.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<AppUser> _users;
    private readonly RoleManager<AppRole> _roles;

    public AdminController(
        UserManager<AppUser> users,
        RoleManager<AppRole> roles,
        IAnimalService animalService,
        ICarouselService carouselService,
        IWebHostEnvironment environment)
    {
        _users = users;
        _roles = roles;
    }

    [HttpGet]
    public async Task<IActionResult> UserAdministration(string? search)
    {
        var model = new AdminViewModel { Search = search?.Trim() ?? "" };
        model.AvailableRoles = _roles.Roles
            .Where(r => r.Name != null)
            .Select(r => r.Name!)
            .OrderBy(name => name)
            .ToList();

        var people = _users.Users.ToList();
        if (!string.IsNullOrWhiteSpace(model.Search))
        {
            people = people.Where(u =>
                (u.UserName?.Contains(model.Search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Email?.Contains(model.Search, StringComparison.OrdinalIgnoreCase) ?? false))
                .ToList();
        }

        foreach (var person in people.OrderBy(u => u.UserName))
        {
            model.Users.Add(new AdminRowViewModel
            {
                Id = person.Id.ToString(),
                UserName = person.UserName ?? "",
                Email = person.Email ?? "",
                IsLocked = await _users.IsLockedOutAsync(person),
                IsCurrentUser = _users.GetUserId(User) == person.Id.ToString(),
                Roles = (await _users.GetRolesAsync(person)).OrderBy(r => r).ToList()
            });
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id, string? search)
    {
        var person = await _users.FindByIdAsync(id);
        if (person == null) return NotFound();
        if (_users.GetUserId(User) == id)
        {
            TempData["Error"] = "Nemůžete zablokovat vlastní účet.";
            return RedirectToAction(nameof(UserAdministration), new { search });
        }

        var currentlyLocked = await _users.IsLockedOutAsync(person);
        if (!currentlyLocked && await _users.IsInRoleAsync(person, "Admin"))
        {
            var admins = await _users.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                TempData["Error"] = "Nelze zablokovat posledního administrátora.";
                return RedirectToAction(nameof(UserAdministration), new { search });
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
                result = await _users.SetLockoutEndDateAsync(person, DateTimeOffset.MaxValue);
        }

        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? (currentlyLocked ? "Účet byl odblokován." : "Účet byl zablokován.")
            : string.Join(" ", result.Errors.Select(e => e.Description));
        return RedirectToAction(nameof(UserAdministration), new { search });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddRole(string id, string role, string? search)
    {
        var person = await _users.FindByIdAsync(id);
        if (person == null) return NotFound();
        if (string.IsNullOrWhiteSpace(role) || !await _roles.RoleExistsAsync(role))
            return BadRequest("Neplatná role.");

        if (await _users.IsInRoleAsync(person, role))
        {
            TempData["Error"] = "Uživatel tuto roli již má.";
            return RedirectToAction(nameof(UserAdministration), new { search });
        }
        var result = await _users.AddToRoleAsync(person, role);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "Role byla přidána."
            : string.Join(" ", result.Errors.Select(e => e.Description));
        return RedirectToAction(nameof(UserAdministration), new { search });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRole(string id, string role, string? search)
    {
        var person = await _users.FindByIdAsync(id);
        if (person == null) return NotFound();
        if (string.IsNullOrWhiteSpace(role) || !await _roles.RoleExistsAsync(role))
            return BadRequest("Neplatná role.");

        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            if (_users.GetUserId(User) == id)
            {
                TempData["Error"] = "Nemůžete odebrat administrátorskou roli sami sobě.";
                return RedirectToAction(nameof(UserAdministration), new { search });
            }
            var admins = await _users.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                TempData["Error"] = "Nelze odebrat posledního administrátora.";
                return RedirectToAction(nameof(UserAdministration), new { search });
            }
        }

        if (!await _users.IsInRoleAsync(person, role))
        {
            TempData["Error"] = "Uživatel tuto roli nemá.";
            return RedirectToAction(nameof(UserAdministration), new { search });
        }

        var result = await _users.RemoveFromRoleAsync(person, role);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "Role byla odebrána."
            : string.Join(" ", result.Errors.Select(e => e.Description));
        return RedirectToAction(nameof(UserAdministration), new { search });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id, string? search)
    {
        var person = await _users.FindByIdAsync(id);
        if (person == null)
        {
            TempData["Error"] = "Uživatel nebyl nalezen.";
            return RedirectToAction(nameof(UserAdministration), new { search });
        }

        if (_users.GetUserId(User) == id)
        {
            TempData["Error"] = "Svůj účet nemůžete odstranit v administraci. Použijte nastavení účtu.";
            return RedirectToAction(nameof(UserAdministration), new { search });
        }

        if (await _users.IsInRoleAsync(person, "Admin"))
        {
            var admins = await _users.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                TempData["Error"] = "Nelze odstranit posledního administrátora.";
                return RedirectToAction(nameof(UserAdministration), new { search });
            }
        }

        var result = await _users.DeleteAsync(person);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Succeeded
            ? "Uživatelský účet byl odstraněn."
            : string.Join(" ", result.Errors.Select(e => e.Description));

        return RedirectToAction(nameof(UserAdministration), new { search });
    }
}