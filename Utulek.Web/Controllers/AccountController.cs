using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Infrastructure.Identity;
using Utulek.Web.Models;

    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<User> _userManager;
        private readonly IAdoptionService _adoptionService;

        public AccountController(IAccountService accountService,UserManager<User> userManager, IAdoptionService adoptionService)
        {
            _accountService = accountService;
            _userManager = userManager;
            _adoptionService = adoptionService;
            
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var success = await _accountService.LoginAsync(email, password);
            if (success)
            {
                await _accountService.LoginAsync(email, password);
                TempData["SuccessMessage"] = "Přihlášení proběhlo úspěšně!";
                return RedirectToAction("Index", "Home"); 
            }
            ViewBag.Error = "Neplatné přihlašovací údaje.";
            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string userName, string email, string password, string firstName, string lastName, string phone, DateTime? birthDate)
        {
            var success = await _accountService.RegisterAsync(userName, email, password, firstName, lastName, phone, birthDate);
            if (success)
            {
                await _accountService.LoginAsync(email, password);

                TempData["SuccessMessage"] = "Registrace proběhla úspěšně!";
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = "Registrace se nezdařila.";
            return View();
            
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _accountService.LogoutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult ForgotPassword() => View();
        public IActionResult Settings() => View();

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyAdoptions()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Challenge();

            var adoptions = _adoptionService.GetAdoptionsByUser(user.Id);

            var model = adoptions.Select(a => new MyAdoptionViewModel
            {
                AnimalId = a.AnimalId,
                AnimalName = a.Animal.Name,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
            }).ToList();

            return View(model);
        }
    }
