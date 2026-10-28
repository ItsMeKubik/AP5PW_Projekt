using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Web.Models;
using System.Linq;
using Utulek.Domain.Entities;

namespace Utulek.Web.Controllers
{
    public class AnimalsController : Controller
    {
        private readonly IAnimalService _animalService;
        private readonly ICarouselService _carouselService;

        // 1. Injekce vaší služby přes konstruktor
        public AnimalsController(
            IAnimalService animalService,
            ICarouselService carouselService)
        {
            _animalService = animalService;
            _carouselService = carouselService;
        }

        // 2. Univerzální metoda reagující na kliknutí v menu
        public IActionResult Index(int? categoryId)
        {
            // 1. Získáme zvířata z databáze
            var animals = categoryId.HasValue
                ? _animalService.GetAnimalsByCategory(categoryId.Value)
                : _animalService.GetAllAnimals();

            // 2. Překlopíme je do ViewModelu (aby fungovaly parťákovy helpery)
            var viewModel = animals.Select(a => new AnimalViewModel
            {
                Id = a.Id,
                Name = a.Name,
                Gender = a.Gender.ToString(),
                Age = a.Age,
                Description = a.Description,
                State = a.State.ToString(),
                CategoryName = a.AnimalCategory?.AnimalType.ToString() ?? "Neznámá",
                DisplayName = AnimalDisplayHelper.GetAnimalName(a.AnimalCategory?.AnimalType, a.Gender),
                Introduction = AnimalDisplayHelper.GetIntroduction(a)
            }).ToList();

            // 3. ROZHODNUTÍ O ŠABLONĚ (Který soubor se načte)
            // Pokud uživatel klikl na "Zvířátka k adopci" (žádné ID kategorie), 
            // načteme nějakou vaši hlavní šablonu (např. vytvořte Index.cshtml nebo to pošlete jinam).
            if (!categoryId.HasValue)
            {
                return View("Index", viewModel);
            }

            // Pokud vybral kategorii, určíme šablonu podle ID z vašeho seedingu
            // (1 = Cat, 2 = Parrot, 3 = Hamster, 4 = Dog)
            string viewName = categoryId.Value switch
            {
                1 => "Cats",      // Načte Views/Animals/Cats.cshtml
                2 => "Dogs",   // Načte Views/Animals/Dogs.cshtml
                3 => "Parrots",  // Načte Views/Animals/Parrots.cshtml
                4 => "Hamsters",      // Načte Views/Animals/Hamsters.cshtml
                _ => "Index"      // Záloha, kdyby ID neexistovalo
            };

            // 4. Pošleme data do specificky vybraného souboru
            return View(viewName, viewModel);

            
        }

 public IActionResult Details(int id)
        {
            var animal = _animalService.GetAnimalById(id);
            if (animal == null)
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
                CategoryName = "Neznámá kategorie"	,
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

                CategoryName =
                    a.AnimalCategory?.AnimalType.ToString() ?? "Neznámá",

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

    }
}