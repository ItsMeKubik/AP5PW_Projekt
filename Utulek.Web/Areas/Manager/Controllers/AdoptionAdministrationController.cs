using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Utulek.Web.Models;
using System;
using System.Linq;

namespace Utulek.Web.Areas.Manager.Controllers
{
    [Area("Manager")]
    [Authorize(Roles = "Admin, Manager")]
    public class AdoptionAdministrationController : Controller
    {
        private readonly IAdoptionService _adoptionService;
        private readonly IAnimalService _animalService;

        public AdoptionAdministrationController(
            IAdoptionService adoptionService,
            IAnimalService animalService)
        {
            _adoptionService = adoptionService;
            _animalService = animalService;
        }

        [HttpGet]
        public IActionResult AdoptionAdministration(string? search)
        {
            var adoptions = _adoptionService.GetAllAdoptions().ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                adoptions = adoptions.Where(a =>
                    a.UserId.ToString() == search ||
                    a.AnimalId.ToString() == search
                ).ToList();
            }

            var model = new AdoptionAdministrationViewModel
            {
                Search = search ?? "",
                Adoptions = adoptions
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EndAdoption(int id)
        {
            var adoption = _adoptionService.GetAdoptionById(id);
            if (adoption == null) return NotFound();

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

            TempData["Success"] = "Adopce byla úspěšně zastavena.";
            return RedirectToAction(nameof(AdoptionAdministration));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAdoption(int id)
        {
            var adoption = _adoptionService.GetAdoptionById(id);
            if (adoption == null) return NotFound();

            int animalId = adoption.AnimalId;
            _adoptionService.DeleteAdoption(id);

            var animal = _animalService.GetAnimalById(animalId);
            if (animal != null)
            {
                animal.NumberOfAdoptees = Math.Max(0, animal.NumberOfAdoptees - 1);
                if (animal.NumberOfAdoptees == 0)
                {
                    animal.State = AnimalState.ForAdoption;
                }
                _animalService.UpdateAnimal(animal);
            }

            TempData["Success"] = "Adopce byla trvale smazána.";
            return RedirectToAction(nameof(AdoptionAdministration));
        }

        [HttpGet]
        public IActionResult EditAdoption(int id)
        {
            var adoption = _adoptionService.GetAdoptionById(id);
            if (adoption == null) return NotFound();

            return View(adoption);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditAdoption(Adoption model)
        {
            var existing = _adoptionService.GetAdoptionById(model.Id);
            if (existing == null) return NotFound();

            existing.StartDate = model.StartDate;
            existing.EndDate = model.EndDate;
                
            _adoptionService.UpdateAdoption(existing);

            TempData["Success"] = "Adopce byla úspěšně upravena.";
            return RedirectToAction(nameof(AdoptionAdministration));
        }
    }
}