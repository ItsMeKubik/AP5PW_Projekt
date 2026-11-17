using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Infrastructure.Identity;
using Utulek.Web.Models;
using Utulek.Domain.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Utulek.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly UserManager<User> _userManager;
        private readonly IAdoptionService _adoptionService;
        private readonly IAnimalService _animalService; // Přidáno pro rušení adopcí

        public AccountController(
            IAccountService accountService,
            UserManager<User> userManager, 
            IAdoptionService adoptionService,
            IAnimalService animalService)
        {
            _accountService = accountService;
            _userManager = userManager;
            _adoptionService = adoptionService;
            _animalService = animalService;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var success = await _accountService.LoginAsync(email, password);

            if (success)
            {
                TempData["SuccessMessage"] = "Přihlášení proběhlo úspěšně!";
                return RedirectToAction("Index", "Home");
            }

            var user = await _userManager.FindByEmailAsync(email);

            if (user != null && await _userManager.IsLockedOutAsync(user))
            {
                ViewBag.Error = "Váš účet byl zablokován administrátorem. " +
                                "Pro více informací kontaktujte správce útulku.";
            }
            else
            {
                ViewBag.Error = "Neplatné přihlašovací údaje.";
            }

            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // Kontrola validace - zde se aktivuje váš StrongPassword a PastDate atribut
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            
            var existingUserByName = await _userManager.FindByNameAsync(model.UserName);
            if (existingUserByName != null)
            {
                // První text "UserName" musí přesně sedět s názvem vlastnosti v RegisterViewModelu!
                ModelState.AddModelError("UserName", "Tato přezdívka je již obsazená.");
                return View(model);
            }

            // --- PŘIDÁNO: Kontrola obsazenosti E-mailu ---
            var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingUserByEmail != null)
            {
                ModelState.AddModelError("Email", "Tento e-mail je již zaregistrovaný.");
                return View(model);
            }
            // --- KONEC PŘIDANÉ ČÁSTI ---

            var success = await _accountService.RegisterAsync(
                model.UserName, 
                model.Email, 
                model.Password, 
                model.FirstName, 
                model.LastName, 
                model.Phone, 
                model.BirthDate);

            if (success)
            {
                await _accountService.LoginAsync(model.Email, model.Password);

                TempData["SuccessMessage"] = "Registrace proběhla úspěšně!";
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = "Registrace se nezdařila.";
            return View(model);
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
                AdoptionId = a.Id,
                AnimalId = a.AnimalId,
                AnimalName = a.Animal?.Name ?? "Neznámé zvíře",
                StartDate = a.StartDate,
                EndDate = a.EndDate
            }).ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> CancelAdoption(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var adoption = _adoptionService.GetAdoptionById(id);
            
            // Ochrana: Zrušit lze jen existující adopci, která patří aktuálnímu uživateli
            if (adoption == null || adoption.UserId != user.Id) 
            {
                return NotFound();
            }

            adoption.EndDate = DateTime.Now;
            _adoptionService.UpdateAdoption(adoption);

            var animal = _animalService.GetAnimalById(adoption.AnimalId);
            if (animal != null)
            {
                animal.NumberOfAdoptees = Math.Max(0, animal.NumberOfAdoptees - 1);
                if (animal.NumberOfAdoptees == 0)
                {
                    animal.State = AnimalState.ForAdoption;
                }
                _animalService.UpdateAnimal(animal);
            }

            TempData["Success"] = "Adopce byla úspěšně zrušena.";
            return RedirectToAction(nameof(MyAdoptions));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public IActionResult DepositCredit()
        {
            return View(new DepositCreditViewModel());
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DepositCredit(DepositCreditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            // Přičtení částky přímo přes UserManager
            user.Money += model.Amount;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = $"Úspěšně jste dobili {model.Amount} Kč na svůj účet.";
                return RedirectToAction(nameof(DepositCredit));
            }

            ModelState.AddModelError(string.Empty, "Došlo k systémové chybě při dobíjení kreditu.");
            return View(model);
        }
    }
}