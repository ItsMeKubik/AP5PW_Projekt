
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Web.Models;

namespace Utulek.Web.Areas.Manager.Controllers;

[Area("Manager")]
[Authorize(Roles = "Admin, Manager")]
public class AdoptionAdministrationController : Controller
{
    private readonly IAdoptionService _adoptionService;

    public AdoptionAdministrationController(
        IAdoptionService adoptionService)
    {
        _adoptionService = adoptionService;
    }

    [HttpGet]
    public IActionResult AdoptionAdministration(string? search)
    {
        var adoptions = _adoptionService
            .GetAllAdoptions()
            .ToList();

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
}
