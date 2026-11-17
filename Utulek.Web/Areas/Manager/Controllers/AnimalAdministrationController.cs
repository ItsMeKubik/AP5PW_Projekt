using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Utulek.Web.Models;
using AppUser = Utulek.Infrastructure.Identity.User;
using AppRole = Utulek.Infrastructure.Role;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;

namespace Utulek.Web.Areas.Manager.Controllers;

[Area("Manager")]
[Authorize(Roles = "Admin, Manager")]
public class AnimalAdministrationController : Controller
{
    private readonly IAnimalService _animalService;
    private readonly ICarouselService _carouselService;
    private readonly IWebHostEnvironment _environment;
    
    // --- PŘIDÁNO: Služba pro správu adopcí ---
    private readonly IAdoptionService _adoptionService;
    // --- KONEC PŘIDANÉ ČÁSTI ---

    public AnimalAdministrationController (
        UserManager<AppUser> users,
        RoleManager<AppRole> roles,
        IAnimalService animalService,
        ICarouselService carouselService,
        IWebHostEnvironment environment,
        // --- PŘIDÁNO: Parametr v konstruktoru ---
        IAdoptionService adoptionService
        // --- KONEC PŘIDANÉ ČÁSTI ---
        )
    {
        _animalService = animalService;
        _carouselService = carouselService;
        _environment = environment;
        
        // --- PŘIDÁNO: Přiřazení služby ---
        _adoptionService = adoptionService;
        // --- KONEC PŘIDANÉ ČÁSTI ---
    }
    
    [HttpGet]
    public IActionResult AnimalAdministration(string? search)
    {
        var model = new AnimalAdministrationViewModel
        {
            Search = search?.Trim() ?? ""
        };

        var animals = string.IsNullOrWhiteSpace(model.Search)
            ? _animalService.GetAllAnimals()
            : _animalService.SearchAnimalsByName(model.Search);

        model.Animals = animals.ToList();
        var carouselImages = _carouselService.GetAllCarousels()
        .Where(i=>i.AnimalId.HasValue).ToList();
        model.ImageUrls = model.Animals.ToDictionary(
            a=>a.Id,
            a=>carouselImages.FirstOrDefault(i=>i.AnimalId == a.Id)?.ImageSrc);

        return View(model);
    }

    [HttpGet]
    public IActionResult AddAnimal() => View(new AnimalFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAnimal(AnimalFormViewModel form)
    {
        if (!ModelState.IsValid) return View(form);

        var animal = new Animal
        {
            Id = 0,
            Name = form.Name.Trim(),
            Age = form.Age,
            State = form.State,
            Gender = form.Gender,
            Description = form.Description,
            AnimalCategoryId = form.AnimalCategoryId + 1,
            NumberOfAdoptees = form.NumberOfAdoptees
        };
        _animalService.AddAnimal(animal);
        
        if (form.ImageFile is { Length: > 0 } image)
        {
            if (animal.Id <= 0)
            {
                TempData["Error"] = "Zvíře bylo přidáno, ale fotografie se neuložila: chybí ID z databáze.";
                return RedirectToAction(nameof(AnimalAdministration));
            }
            await SaveImageAsync(animal, image);
        }
        TempData["Success"] = "Zvíře bylo přidáno.";
        return RedirectToAction(nameof(AnimalAdministration));
    }

    [HttpGet]
    public IActionResult EditAnimal(int id)
    {
        var animal = _animalService.GetAnimalById(id);
        if (animal == null) return NotFound();
        return View(new AnimalFormViewModel
        {
            Id = animal.Id,
            Name = animal.Name,
            Age = animal.Age,
            State = animal.State,
            Gender = animal.Gender,
            Description = animal.Description,
            AnimalCategoryId = animal.AnimalCategoryId - 1,
            NumberOfAdoptees = animal.NumberOfAdoptees,
            Image = GetAnimalImage(animal.Id)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAnimal(int id, AnimalFormViewModel form)
    {
        if (id != form.Id) return BadRequest();
        var animal = _animalService.GetAnimalById(id);
        if (animal == null) return NotFound();
        if (!ModelState.IsValid)
        {
            form.Image = GetAnimalImage(id);
            return View(form);
        }

        // --- PŘIDÁNO: Uchování původního stavu pro pozdější kontrolu ---
        var previousState = animal.State;
        // --- KONEC PŘIDANÉ ČÁSTI ---

        animal.Name = form.Name.Trim();
        animal.Age = form.Age;
        animal.State = form.State;
        animal.Gender = form.Gender;
        animal.Description = form.Description;
        animal.AnimalCategoryId = form.AnimalCategoryId + 1;
        animal.NumberOfAdoptees = form.NumberOfAdoptees;
        _animalService.UpdateAnimal(animal);
        
        var photo = GetAnimalImage(id);
        if (photo != null)
        {
            photo.ImageAlt = animal.Name;
            photo.Title = animal.Name.Length <= 50 ? animal.Name : animal.Name[..50];
            _carouselService.UpdateCarousel(photo);
        }

        if (form.ImageFile is { Length: > 0 } newImage)
            await SaveImageAsync(animal, newImage);

        // --- PŘIDÁNO: Automatické ukončení adopcí při úhynu nebo odebrání ---
        if (previousState != form.State && 
            (form.State == AnimalState.Deceased /* || form.State == AnimalState.Departed */))
        {
            var adoptions = _adoptionService.GetAllAdoptions()
                .Where(a => a.AnimalId == id && (a.EndDate == null || a.EndDate > DateTime.Now))
                .ToList();

            foreach (var adoption in adoptions)
            {
                adoption.EndDate = DateTime.Now;
                _adoptionService.UpdateAdoption(adoption);
            }
        }
        // --- KONEC PŘIDANÉ ČÁSTI ---

        TempData["Success"] = "Zvíře bylo upraveno.";
        return RedirectToAction(nameof(AnimalAdministration));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ArchiveAnimal(int id)
    {
        var animal = _animalService.GetAnimalById(id);
        if (animal == null) return NotFound();
        if (!Enum.TryParse<AnimalState>("Archived", ignoreCase: true, out var archived)
            || !Enum.IsDefined(typeof(AnimalState), archived))
        {
            TempData["Error"] = "Archivaci nelze provést: v AnimalState chybí hodnota Archived.";
            return RedirectToAction(nameof(AnimalAdministration));
        }
        animal.State = archived;
        _animalService.UpdateAnimal(animal);
        TempData["Success"] = "Zvíře bylo archivováno.";
        return RedirectToAction(nameof(AnimalAdministration));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteAnimal(int id)
    {
        var animal = _animalService.GetAnimalById(id);
        if (animal == null) return NotFound();
        var photo = GetAnimalImage(id);
        if (photo != null) _carouselService.DeleteCarousel(photo.Id);
        _animalService.DeleteAnimal(id);
        if (photo != null) DeleteOwnedFile(photo.ImageSrc);
        TempData["Success"] = "Zvíře bylo trvale odstraněno.";
        return RedirectToAction(nameof(AnimalAdministration));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteAnimalPhoto(int animalId, int photoId)
    {
        if (_animalService.GetAnimalById(animalId) == null) return NotFound();
        var photo = _carouselService.GetCarouselById(photoId);
        if (photo == null || photo.AnimalId != animalId) return NotFound();

        _carouselService.DeleteCarousel(photoId);
        DeleteOwnedFile(photo.ImageSrc);
        TempData["Success"] = "Fotografie byla odstraněna.";
        return RedirectToAction(nameof(EditAnimal), new { id = animalId });
    }

    private Carousel? GetAnimalImage(int animalId) =>
        _carouselService.GetAllCarousels()
            .FirstOrDefault(photo => photo.AnimalId == animalId);

    private string ImageDirectory => Path.Combine(
        _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot"),
        "images", "animals");

    private void DeleteOwnedFile(string? imageSrc)
    {
        if (string.IsNullOrWhiteSpace(imageSrc)) return;
        const string prefix = "/images/animals/";
        if (!imageSrc.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return;
        var filename = imageSrc[prefix.Length..];
        if (filename != Path.GetFileName(filename)) return;
        var path = Path.Combine(ImageDirectory, filename);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }

    private async Task SaveImageAsync(Animal animal, IFormFile image)
    {
        Directory.CreateDirectory(ImageDirectory);
        var filename = Guid.NewGuid().ToString("N") + Path.GetExtension(image.FileName);
        var path = Path.Combine(ImageDirectory, filename);
        var src = "/images/animals/" + filename;

        await using (var stream = new FileStream(path, FileMode.CreateNew))
        {
            await image.CopyToAsync(stream);
        }

        var carousel = GetAnimalImage(animal.Id);
        if (carousel == null)
        {
            _carouselService.AddCarousel(new Carousel
            {
                Id = 0,
                AnimalId = animal.Id,
                ImageSrc = src,
                ImageAlt = animal.Name,
                Title = animal.Name
            });
        }
        else
        {
            var oldSrc = carousel.ImageSrc;
            carousel.ImageSrc = src;
            carousel.ImageAlt = animal.Name;
            carousel.Title = animal.Name;
            _carouselService.UpdateCarousel(carousel);
            DeleteOwnedFile(oldSrc);
        }
    }
}