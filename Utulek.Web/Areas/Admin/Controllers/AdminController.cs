using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Web.Models;

namespace Utulek.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IUserAdminService _userAdminService;

    public AdminController(IUserAdminService userAdminService)
    {
        _userAdminService = userAdminService;
    }

    [HttpGet]
    public async Task<IActionResult> UserAdministration(string? search)
    {
        var currentUserName = User.Identity?.Name;
        var users = await _userAdminService.GetUsersAsync(search);

        var model = new AdminViewModel
        {
            Search = search?.Trim() ?? "",
            AvailableRoles = await _userAdminService.GetAvailableRolesAsync(),
            Users = users.Select(u => new AdminRowViewModel
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                IsLocked = u.IsLocked,
                IsCurrentUser = string.Equals(u.UserName, currentUserName, StringComparison.OrdinalIgnoreCase),
                Roles = u.Roles
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleLock(string id, string? search)
    {
        var (succeeded, message, notFound) = await _userAdminService.ToggleLockAsync(id, User.Identity?.Name);
        if (notFound)
        {
            return NotFound();
        }

        TempData[succeeded ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(UserAdministration), new { search });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddRole(string id, string role, string? search)
    {
        var (succeeded, message, notFound, badRequest) = await _userAdminService.AddRoleAsync(id, role);
        if (notFound)
        {
            return NotFound();
        }

        if (badRequest)
        {
            return BadRequest(message);
        }

        TempData[succeeded ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(UserAdministration), new { search });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveRole(string id, string role, string? search)
    {
        var (succeeded, message, notFound, badRequest) = await _userAdminService.RemoveRoleAsync(id, role, User.Identity?.Name);
        if (notFound)
        {
            return NotFound();
        }

        if (badRequest)
        {
            return BadRequest(message);
        }

        TempData[succeeded ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(UserAdministration), new { search });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id, string? search)
    {
        var (succeeded, message) = await _userAdminService.DeleteUserAsync(id, User.Identity?.Name);
        TempData[succeeded ? "Success" : "Error"] = message;
        return RedirectToAction(nameof(UserAdministration), new { search });
    }
}