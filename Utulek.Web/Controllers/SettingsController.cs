using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AppUser = Utulek.Infrastructure.Identity.User;

[Authorize]
public class SettingsController : Controller
{
    private readonly UserManager<AppUser> _users;
    private readonly SignInManager<AppUser> _signInManager;

    public SettingsController(UserManager<AppUser> users, SignInManager<AppUser> signInManager)
    {
        _users = users;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount()
    {
        var person = await _users.GetUserAsync(User);
        if (person == null)
            return Challenge();

        if (await _users.IsInRoleAsync(person, "Admin"))
        {
            var admins = await _users.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1)
            {
                TempData["Error"] = "Poslední administrátor nemůže odstranit svůj účet.";
                return RedirectToAction(nameof(Index));
            }
        }

        var result = await _users.DeleteAsync(person);
        if (!result.Succeeded)
        {
            TempData["Error"] = string.Join(" ", result.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }

        await _signInManager.SignOutAsync();
        TempData["SuccessMessage"] = "Váš účet byl trvale odstraněn.";
        return RedirectToAction("Index", "Home");
    }
}