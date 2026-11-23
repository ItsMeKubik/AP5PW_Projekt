using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Web.Models;
using System.Linq;
using Utulek.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Utulek.Web.Controllers
{
    public class AnimalsController : Controller
    {
        private readonly IAnimalService _animalService;
        private readonly ICarouselService _carouselService;
        private readonly IAdoptionService _adoptionService;
        private readonly IPaymentService _paymentService;
        private readonly IAccountService _accountService;

        public AnimalsController(
            IAnimalService animalService,
            ICarouselService carouselService,
            IAdoptionService adoptionService,
            IPaymentService paymentService,
            IAccountService accountService)
        {
            _animalService = animalService;
            _carouselService = carouselService;
            _adoptionService = adoptionService;
            _paymentService = paymentService;
            _accountService = accountService;
        }

        public IActionResult Index(int? categoryId)
        {
            var animals = categoryId.HasValue
                ? _animalService.GetAnimalsByCategory(categoryId.Value)
                : _animalService.GetAllAnimals()
                .Where(a => a.State != AnimalState.Departed)
                .ToList();
            var viewModel = CreateAnimalViewModels(animals);
            if (!categoryId.HasValue)
            {
                return View("Index", viewModel);
            }

            string viewName = categoryId.Value switch
            {
                1 => "Cats",
                2 => "Dogs",
                3 => "Parrots",
                4 => "Hamsters",
                _ => "Index"
            };

            return View(viewName, viewModel);
        }

        public IActionResult Details(int id)
        {
            var animal = _animalService.GetAnimalById(id);
            if (animal == null || animal.State == AnimalState.Departed)
            {
                return NotFound();
            }
            var image = _carouselService.GetAllCarousels()
                .FirstOrDefault(c => c.AnimalId == id);

            var animalViewModel = new AnimalViewModel
            {
                Id = animal.Id,
                Name = animal.Name,
                Age = animal.Age,
                Description = animal.Description,
                Gender = animal.Gender.ToString(),
                State = animal.State.ToString(),
                CategoryName = "Neznámá kategorie",
                DisplayName = animal.Name,
                Introduction = animal.Description ?? "",
                ImageSrc = image?.ImageSrc
            };

            return View(animalViewModel);
        }

        public IActionResult ForAdoption()
        {
            var animals = _animalService.GetAllAnimals()
                .Where(a => a.State == AnimalState.ForAdoption);

            var viewModel = CreateAnimalViewModels(animals);

            return View(viewModel);
        }

        public IActionResult RainbowBridge()
        {
            var animals = _animalService.GetAllAnimals()
                .Where(a => a.State == AnimalState.Deceased);

            var viewModel = CreateAnimalViewModels(animals);

            return View(viewModel);
        }

        private List<AnimalViewModel> CreateAnimalViewModels(
            IEnumerable<Animal> animals)
        {
            var images = _carouselService.GetAllCarousels().ToList();

            return animals.Select(a => new AnimalViewModel
            {
                Id = a.Id,
                Name = a.Name,
                Gender = a.Gender.ToString(),
                Age = a.Age,
                Description = a.Description,
                State = a.State.ToString(),

                CategoryName = a.AnimalCategoryId switch
                {
                    1 => "Cat",
                    2 => "Dog",
                    3 => "Parrot",
                    4 => "Hamster",
                    _ => "Neznámá"
                },

                DisplayName = AnimalDisplayHelper.GetAnimalName(
                    a.AnimalCategory?.AnimalType,
                    a.Gender),

                Introduction = AnimalDisplayHelper.GetIntroduction(a),

                StatusText = AnimalDisplayHelper.GetStatusText(
                    a.State,
                    a.Gender,
                    a.AnimalCategory?.AnimalType),

                ImageSrc = images
                    .FirstOrDefault(c => c.AnimalId == a.Id)?.ImageSrc

            }).ToList();
        }

        [Authorize]
        [HttpGet]
        public IActionResult AdoptAnimal(int id)
        {
            var animal = _animalService.GetAnimalById(id);
            if (animal == null)
                return NotFound();

            if (animal.State != AnimalState.ForAdoption)
            {
                TempData["Error"] = "Toto zvíře bohužel aktuálně nelze adoptovat.";
                return RedirectToAction(nameof(Details), new { id });
            }

            var image = _carouselService.GetAllCarousels()
                .FirstOrDefault(c => c.AnimalId == id);

            var model = new AnimalViewModel
            {
                Id = animal.Id,
                Name = animal.Name,
                Age = animal.Age,
                Description = animal.Description,
                Gender = animal.Gender.ToString(),
                State = animal.State.ToString(),
                CategoryName = "Neznámá kategorie",
                DisplayName = animal.Name,
                Introduction = animal.Description ?? "",
                ImageSrc = image?.ImageSrc
            };

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Adopt(int id, string paymentPlan, int months = 1)
        {
            var animal = _animalService.GetAnimalById(id);
            if (animal == null || animal.State != AnimalState.ForAdoption)
            {
                TempData["Error"] = "Toto zvíře bohužel aktuálně nelze adoptovat.";
                return RedirectToAction(nameof(Details), new { id = id });
            }

            var user = User.Identity?.Name != null
                ? await _accountService.GetUserByUserNameAsync(User.Identity.Name)
                : null;
            if (user == null) return Challenge();

            double pricePerMonth = 300;
            int monthsToAdopt = 1;

            if (paymentPlan == "once")
            {
                monthsToAdopt = Math.Max(1, Math.Min(36, months));
            }
            else if (paymentPlan == "yearly")
            {
                monthsToAdopt = 12;
            }

            double totalPrice = monthsToAdopt * pricePerMonth;

            if (user.Money < totalPrice)
            {
                TempData["Error"] = $"Nedostatek prostředků. Částka k úhradě je {totalPrice} Kč, ale váš zůstatek je pouze {user.Money} Kč.";
                return RedirectToAction(nameof(AdoptAnimal), new { id = id });
            }

            await _accountService.ChangeUserMoneyAsync(user.Id, -totalPrice);

            var adoption = new Adoption
            {
                Id = 0,
                AnimalId = id,
                UserId = user.Id,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(monthsToAdopt)
            };
            _adoptionService.AddAdoption(adoption);

            var payment = new Payment
            {
                Id = 0,
                Price = totalPrice,
                PaymentDate = DateTime.Now,
                State = (PaymentState)1,
                AdoptionId = adoption.Id
            };
            _paymentService.AddPayment(payment);

            animal.NumberOfAdoptees += 1;
            animal.State = AnimalState.Adopted;
            _animalService.UpdateAnimal(animal);

            TempData["Success"] = $"Adopce v pořádku vyřízena. Zvířátko bylo adoptováno na {monthsToAdopt} měsíc(ů) a z účtu bylo strženo {totalPrice} Kč.";
            return RedirectToAction(nameof(Details), new { id = id });
        }
    }
}