using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Utulek.Web.Models;
using AppUser = Utulek.Infrastructure.Identity.User;
using AppRole = Utulek.Infrastructure.Role;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace Utulek.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin, Manager")]
public class AdminController : Controller
{
    private readonly UserManager<AppUser> _users;
    private readonly RoleManager<AppRole> _roles;
    private readonly IAnimalService _animalService;
    private readonly ICarouselService _carouselService;
    private readonly IWebHostEnvironment _environment;

    public AdminController(
        UserManager<AppUser> users,
        RoleManager<AppRole> roles,
        IAnimalService animalService,
        ICarouselService carouselService,
        IWebHostEnvironment environment)
    {
        _users = users;
        _roles = roles;
        _animalService = animalService;
        _carouselService = carouselService;
        _environment = environment;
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
            AnimalCategoryId = form.AnimalCategoryId,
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
            AnimalCategoryId = animal.AnimalCategoryId,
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

        animal.Name = form.Name.Trim();
        animal.Age = form.Age;
        animal.State = form.State;
        animal.Gender = form.Gender;
        animal.Description = form.Description;
        animal.AnimalCategoryId = form.AnimalCategoryId;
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
    public IActionResult AdoptionAdministration()
    {
        var model = new AdoptionAdministrationViewModel();
        return View(model);
    }
}