using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;

[Authorize]
public class SettingsController : Controller
{
    private readonly IAccountService _accountService;

    public SettingsController(IAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAccount()
    {
        var user = User.Identity?.Name != null
            ? await _accountService.GetUserByUserNameAsync(User.Identity.Name)
            : null;
        if (user == null)
        {
            return Challenge();
        }

        var (succeeded, error) = await _accountService.DeleteOwnAccountAsync(user.Id);
        if (!succeeded)
        {
            TempData["Error"] = error ?? "Účet se nepodařilo odstranit.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Váš účet byl trvale odstraněn.";
        return RedirectToAction("Index", "Home");
    }
}