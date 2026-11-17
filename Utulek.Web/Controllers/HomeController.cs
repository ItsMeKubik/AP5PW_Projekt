using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Utulek.Application.Abstraction;
using Utulek.Domain.Entities;
using Utulek.Web.Models;

namespace Utulek.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICarouselService _carouselService;
    public HomeController(ICarouselService carouselService)
        {
            _carouselService = carouselService;
        }
    public IActionResult Index()
    {
        var carousels = _carouselService
            .GetAllCarousels(includeProperties: "Animal")
            .Where(c => c.Animal != null &&
                        c.Animal.State != AnimalState.Departed)
            .ToList();

        return View(carousels);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
